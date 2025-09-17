using System;

using GameCore.Utils;


namespace GameCore.Pattern
{
	/// <summary>
	///  Finite state machine.
	/// </summary>
    public class Fsm
    {
		private bool exitState = false;
		public  bool ExitState
        {
			get { return exitState; }
		}

        protected FsmState currentState = null;
        protected FsmState nextState = null;
       
		public Fsm() 
		{

        }

		public virtual void Update()
        {
			if (exitState == false)
            {
            	if (currentState != null && nextState == null)
                {
					currentState.Update();
            	}
			}
        }

		public virtual void LateUpdate()
        {
            if( exitState == true)
            {
                if (currentState != null)
                {
                    currentState.OnExit();
                }

                exitState = false;
                currentState = null;
            }
            if( nextState != null )
            {
                currentState = nextState;
                nextState = null;
                if( currentState != null)
                {
                    currentState.OnEnter();
                }
            }
        }

		public virtual void OnApplicationPaused()
        {
            if (exitState == false && currentState != null)
            {
                currentState.OnPause();
            }
        }
     
		public virtual void OnApplicationResumed()
        {
            if (exitState == false && currentState != null)
            {
				currentState.OnResume();
            }
        }
   
		public virtual void ChangeState(FsmState newState)
        {
			if( newState != null)
                DLogger.Warning("being state : {0}", newState.ToString());
			else
                DLogger.Warning("being state is null.");

            nextState = newState;
            exitState = true;
        }

        public bool IsNullState()
        {
            return (currentState == null && nextState == null);
        }

		public virtual void OnDestroy()
        {
			nextState = null;
			currentState = null;
        }

        public virtual void OnApplicationUnloadScene() { }
        public virtual void OnApplicationQuit() { } 
    }
}
