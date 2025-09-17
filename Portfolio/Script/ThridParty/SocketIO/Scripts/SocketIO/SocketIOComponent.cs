#region License
/*
 * SocketIO.cs
 *
 * The MIT License
 *
 * Copyright (c) 2014 Fabio Panettieri
 *
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 *
 * The above copyright notice and this permission notice shall be included in
 * all copies or substantial portions of the Software.
 *
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
 * THE SOFTWARE.
 */

#endregion

//#define SOCKET_IO_DEBUG         // Uncomment this for debug
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Reflection;
using System.Timers;
using System.Diagnostics;

using UnityEngine;

using WebSocketSharp;
using WebSocketSharp.Net;
using UnityEngine.Events;

namespace SocketIO
{
	public class SocketIOComponent
	{
		#region Public Properties

		public WebSocket getsocket { get { return wsocket; } }
        public string getbase64key { get { return wsocket._base64Key; } }
		public string  wssid { get; set; }

        public bool isConnected { get { return wsConnected; } }

        public Action<string> debugMethod;

        #endregion

        #region Private Properties

        private string connected_url = "ws://127.0.0.1:4567/socket.io/?EIO=4&transport=websocket";
        private int connInterval = 10000;
        private int pingInterval = 3000;
        private int pingTimeout = 10000;

        private volatile bool sio_running;
		private bool thPinging;
		private bool thPong;
		private volatile bool wsConnected;
        private bool reconnectflag = false;     // 재연결 사용여부

        private const int interval = 1;
        private float nextTime = 0.0f;
        private DateTime nullTime;
        private DateTime pingSendTime;

        private WebSocket wsocket;

		private Encoder encoder;
		private Decoder decoder;
		private Parser parser;

		private volatile Dictionary<string, List<UnityAction<SocketIOEvent>>> handlers;

        private object eventQueueLock;
		private Queue<SocketIOEvent> eventQueue;

        private bool bRegisteredFunctions = false;
        private bool bInitialized = false;

        private bool _workthread_pause = false;
        private object _workthread_lock = new object();
        private ManualResetEvent workProcessDone;
        private System.Timers.Timer workProcessTimer;

        #endregion

        public SocketIOComponent()
        {
            if (!bInitialized)
            {
                bInitialized = true;

                encoder = new Encoder();
                decoder = new Decoder();
                parser = new Parser();
                handlers = new Dictionary<string, List<UnityAction<SocketIOEvent>>>();
                wssid = null;

                eventQueueLock = new object();
                eventQueue = new Queue<SocketIOEvent>();

                wsocket = new WebSocket();
            }
        }

        ~SocketIOComponent()
        {
            OnDestroy();
        }

        #region Unity interface

        public void PauseWorkThread()
        {
            _workthread_pause = true;
        }

        public void ResumeWorkThread()
        {
            _workthread_pause = false;
            lock (_workthread_lock)
            {
                Monitor.Pulse(_workthread_lock);
            }
        }

        private void OnDisable()
        {
            UnityEngine.Debug.Log("SocketIOComponent OnDisable");
        }

        public void StartSocketIOProcess()
        {
            sio_running = true;
            
            if (debugMethod == null) 
            { 
                debugMethod = UnityEngine.Debug.Log; 
            }

            // start work-process
            //workProcessDone = new ManualResetEvent(true);
            //workProcessTimer = new System.Timers.Timer();
            //workProcessTimer.Elapsed += new ElapsedEventHandler(SocketIOProcess);
            //workProcessTimer.Interval = 300;
            //workProcessTimer.Start();
        }

        public void SocketIOProcess()
        //public void SocketIOProcess(object obj, ElapsedEventArgs e)
        {
            if (!sio_running)
            {
                return;
            }

            //workProcessDone.WaitOne();
            //workProcessDone.Reset();

            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            try
            {
                if (_workthread_pause)
                {
                    lock (_workthread_lock)
                    {
                        Monitor.Wait(_workthread_lock);
                    }
                }

                // 연결 상태 갱신 
                if (wsocket != null)
                {
                    if (wsConnected != wsocket.IsConnected)
                    {
                        wsConnected = wsocket.IsConnected;
                    }
                }

                // event 처리 
                if (eventQueueLock != null)
                {
                    lock (eventQueueLock)
                    {
                        while (eventQueue.Count > 0)
                        {
                            EmitEvent(eventQueue.Dequeue());
                        }
                    }
                }

                // timer 처리 
                if (Time.time >= nextTime)
                {
                    int curseconds = (int)Math.Floor(Time.time);

                    // connect check
                    if (curseconds > 0 && (curseconds % (connInterval / 3000)) == 0)
                    {
                        if (wsocket != null && wsConnected == false)
                        {
                            if (reconnectflag != false) // 재연결 사용여부 체크 
                            {
                                Connect();
                            }
                        }
                    }

                    // ping check
                    if (wsocket != null && wsConnected == true)
                    {
                        // pong recieved check
                        int permitCount = (int)Math.Floor((double)pingTimeout / pingInterval);
                        if (GlobalVariables.pingAccCount > permitCount)
                        {
#if SOCKET_IO_DEBUG
						    debugMethod.Invoke(">>>" + System.Reflection.MethodBase.GetCurrentMethod().Name + " pingAccCount:" + GlobalVariables.pingAccCount + "==> Close");
#endif
                            reconnectflag = false;
                            wsocket.Close();
                        }

                        // send ping 
                        int snd_elipse = (int)DateTime.Now.Subtract(pingSendTime).TotalSeconds;
                        if (snd_elipse < 0 || snd_elipse >= (pingInterval / 1000))
                        {
#if SOCKET_IO_DEBUG
						    debugMethod.Invoke("[SocketIO] PING(" + DateTime.Now.ToLongTimeString() + ")");
#endif
                            thPinging = true;
                            thPong = false;
                            pingSendTime = DateTime.Now;
                            GlobalVariables.pingAccCount++;
                            EmitPacket(new Packet(EnginePacketType.PING, SocketPacketType.SPT_UNKNOWN, 0, "/", -1, null));
                        }
                        else
                        {
#if SOCKET_IO_DEBUG
						    debugMethod.Invoke("[SocketIO] PING snd_elipse: " + snd_elipse);
#endif
                        }
                    }

                    // increase interval 
                    nextTime += interval;
                }
            }
            catch (ThreadAbortException tae)
            {
                if (tae.ExceptionState != null)
                {
                    UnityEngine.Debug.LogWarning(String.Format("workThread:{0} Abort Exception:{1}!", DateTime.Now.ToLongTimeString(), tae.Message));
                }
            }
            finally
            {
                TimeSpan ts = stopWatch.Elapsed;
                string elapsedTime = String.Format("{0:00}.{1:00}", ts.Seconds, ts.Milliseconds / 10);
#if SOCKET_IO_DEBUG
                debugMethod.Invoke(String.Format("workThread:{0}.Elipse({1})", DateTime.Now.ToLongTimeString(), elapsedTime));
#endif 
                //workProcessDone.Set();
            }
        }

        public void OnDestroy()
		{
#if SOCKET_IO_DEBUG
            debugMethod.Invoke(System.Reflection.MethodBase.GetCurrentMethod().Name + " Called");
#endif
            sio_running = false;
            if (wsocket != null && wsocket.IsConnected) 
            { 
                Close(System.Reflection.MethodBase.GetCurrentMethod().Name); 
            }

            if (workProcessTimer != null)
            {
                workProcessTimer.Stop();
                workProcessTimer = null;
            }
        }

#endregion

#region Public Interface
        		
		public bool Connect(string url=null)
		{
            // connect check
            if (wsConnected) {
#if SOCKET_IO_DEBUG
                debugMethod.Invoke(System.Reflection.MethodBase.GetCurrentMethod().Name + " Alreay connected " + connected_url );
#endif
                return true;
            }

            // register webseocket callback functions
            if (!bRegisteredFunctions)
            {
                bRegisteredFunctions = true;

                wsocket.OnOpen += OnOpen;
                wsocket.OnMessage += OnMessage;
                wsocket.OnError += OnError;
                wsocket.OnClose += OnClose;
            }
            
            //reconnectflag = true;
            wsConnected = false;

			if (!string.IsNullOrEmpty(url))
			{
				connected_url = url;
			}
            
            bool ret = wsocket.Connect(connected_url);
            if (ret != true)
            {
                UnityEngine.Debug.Log(String.Format("wsocket.Connect({0}) failed.", connected_url));
                return false;
            }

            // run threads
            if (!sio_running)
            {
                sio_running = true;
                pingSendTime = nullTime;
                GlobalVariables.pingAccCount = 0;
#if SOCKET_IO_DEBUG
                debugMethod.Invoke(System.Reflection.MethodBase.GetCurrentMethod().Name + " Called(" + wsocket.ToString() + ")");
#endif
            }

            return true;
		}

        public void Close()
        {
            Close("CloseToSocketID");
        }

        public void Close(string caller)
		{
#if SOCKET_IO_DEBUG
            debugMethod.Invoke(System.Reflection.MethodBase.GetCurrentMethod().Name + " Called");
#endif
            reconnectflag = false;
            EmitClose();
            wsocket.Close(CloseStatusCode.Normal, String.Format("Close called by {0}", caller));
        }

		public void RegisterOn(string ev, UnityAction<SocketIOEvent> callback)
		{
            if (handlers == null) { 
                return;
            }

            if (!handlers.ContainsKey(ev)) {
                handlers[ev] = new List<UnityAction<SocketIOEvent>>();
			}
#if SOCKET_IO_DEBUG
            debugMethod.Invoke(System.Reflection.MethodBase.GetCurrentMethod().Name + " add: " + ev);
#endif
            handlers[ev].Add(callback);
		}

        public void RegisterOn<T>(UnityAction<SocketIOEvent> callback)
        {
            string ev = typeof(T).Name;
            RegisterOn(ev, callback);
        }

        public void RegisterOff(string ev, UnityAction<SocketIOEvent> callback)
		{
			if (!handlers.ContainsKey(ev)) {
				return;
			}

			List<UnityAction<SocketIOEvent>> l = handlers [ev];
			if (!l.Contains(callback)) {
				return;
			}

			l.Remove(callback);
			if (l.Count == 0) {
				handlers.Remove(ev);
			}
		}

		public void Emit(string ev)
		{
			EmitMessage(-1, string.Format("[\"{0}\"]", ev));
		}

        public void Emit(string ev, JSONObject data)
        {
            EmitMessage(-1, string.Format("[\"{0}\",{1}]", ev, data));
        }

        public void Emit(string ev, string data)
        {
            EmitMessage(-1, string.Format("[\"{0}\",{1}]", ev, data));
        }

        public bool EmitEncodedData(string ev, string data)
        {
            return EmitMessage(-1, string.Format("[\"{0}\",\"{1}\"]", ev, data));
        }

        public void Emit<T>(string data)
        {
            string ev = typeof(T).Name;
            Emit(ev, data);
        }

#endregion

#region Private Methods

		private bool EmitMessage(int id, string raw)
		{
			return EmitPacket(new Packet(EnginePacketType.MESSAGE, SocketPacketType.SPT_EVENT, 0, "/", id, new JSONObject(raw)));
		}

		private void EmitClose()
		{
			EmitPacket(new Packet(EnginePacketType.MESSAGE, SocketPacketType.SPT_DISCONNECT, 0, "/", -1, new JSONObject("")));
			EmitPacket(new Packet(EnginePacketType.CLOSE));
		}

		protected bool EmitPacket(Packet packet)
		{
#if SOCKET_IO_DEBUG
			debugMethod.Invoke("[SocketIO] " + packet);
#endif
			
            if (wsocket == null)
            {
#if SOCKET_IO_DEBUG
                debugMethod.Invoke(System.Reflection.MethodBase.GetCurrentMethod().Name + " ws == null");
#endif
                return false; 
            }

			try 
            {
                wsocket.Send(encoder.Encode(packet));
			} 
            catch(SocketIOException ex) 
            {
#if SOCKET_IO_DEBUG
				debugMethod.Invoke(ex.ToString());
#endif
                return false;
			}

            return true;
		}

        private void EmitEvent(string type)
        {
            JSONObject url = JSONObject.CreateStringObject(this.wsocket.Url.ToString());
            EmitEvent(new SocketIOEvent(type, url, wsocket._base64Key));
        }

        private void EmitEvent(string type, string reason)
        {
            JSONObject url = JSONObject.CreateStringObject(this.wsocket.Url.ToString());
            if (reason != null)
            {
                url.AddField("reason", reason);
            }
            EmitEvent(new SocketIOEvent(type, url));
        }

        protected void EmitEvent(SocketIOEvent ev)
        {
            if (!handlers.ContainsKey(ev.name))
            {
#if SOCKET_IO_DEBUG
                debugMethod.Invoke(">>> event: " + ev.name + " not in handler.");
#endif
                UnityEngine.Debug.LogWarning(String.Format(">>> event:{0} not in handler.", ev.name));
                return;
            }

            foreach (UnityAction<SocketIOEvent> handler in this.handlers[ev.name])
            {
                try
                {
                    handler.Invoke(ev);
                }
                catch (Exception ex)
                {
#if SOCKET_IO_DEBUG
                    debugMethod.Invoke(">>> event: " + ev.name + ", exception: " + ex.ToString());
#endif
                    UnityEngine.Debug.LogWarning(String.Format(">>> event:{0}, exception:{1}", ev.name, ex.ToString()));
                }
            }
        }

        private void HandleOpen(Packet packet)
		{
            wssid = packet.json["sid"].value_str;
			pingInterval = (int)(packet.json["pingInterval"].value_float);
            pingTimeout = (int)(packet.json["pingTimeout"].value_float);
            GlobalVariables.pingAccCount = 0;
            EmitEvent("open");
		}

		private void HandlePing()
		{
			EmitPacket(new Packet(EnginePacketType.PONG));
		}

		private void HandlePong(Packet packet)
		{
            UInt32 rttmsec = (UInt32)(DateTime.Now - pingSendTime).TotalMilliseconds;
            if (rttmsec > 10000) { rttmsec = 10000; }
            GlobalVariables.pingAccCount--;
            thPong = true;
			thPinging = false;
#if SOCKET_IO_DEBUG
            debugMethod.Invoke("[SocketIO] PONG(cnt: " + GlobalVariables.pingAccCount + ", snd: " + pingSendTime.ToLongTimeString() + ", rcv: " + DateTime.Now.ToLongTimeString() + ")");
#endif
            EmitEvent("pong", rttmsec.ToString());
        }

        private void HandleMessage(Packet packet)
		{
			if(packet.json == null) {
                return;
            }

			if (packet.socketPacketType == SocketPacketType.SPT_EVENT) {
				SocketIOEvent e = parser.Parse(packet.json, wsocket._base64Key);
				lock(eventQueueLock){
                    eventQueue.Enqueue(e);
                }
			}
		}

        private void OnOpen(object sender, EventArgs e)
        {
            EmitEvent("open");
        }

        private void OnError(object sender, ErrorEventArgs e)
		{
            EmitEvent("error", e.Message);
        }

        private void OnClose(object sender, CloseEventArgs e)
		{
            EmitEvent("close");
        }

        private void OnMessage(object sender, MessageEventArgs e)
        {
            Packet packet = decoder.Decode(e);

            switch (packet.enginePacketType)
            {
                case EnginePacketType.OPEN:
                    {
                        HandleOpen(packet);
                    }
                    break;
                case EnginePacketType.CLOSE:
                    {
                        EmitEvent("close", "close by peer");
                    }
                    break;
                case EnginePacketType.PING:
                    {
                        HandlePing();
                    }
                    break;
                case EnginePacketType.PONG:
                    {
                        HandlePong(packet);
                    }
                    break;
                case EnginePacketType.MESSAGE:
                    {
                        HandleMessage(packet);
                    }
                    break;
            }
        }
#endregion
    }
}
