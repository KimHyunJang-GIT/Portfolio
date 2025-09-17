using System;
using System.Collections;

namespace Portfolio.Pattern
{
	/// <summary>
	/// Finite State
	/// </summary>
	public abstract class FsmState 
	{
        private bool isEnter = false;
        public virtual bool IsEnter { get { return isEnter; } }
        public bool isSuspended { get; set; }

        public virtual Type GetRTTI() {
			return this.GetType();
		}

        public FsmState()
        {
            isSuspended = false;
        }

        public virtual bool OnEnter()
        {
            if (isEnter == true)
            {
                return false;
            }

            isEnter = true;
            return true;
        }

        public virtual bool OnExit()
        {
            if (isEnter == false)
            {
                return false;
            }
            isEnter = false;
            return true;
        }

        public virtual void OnOverride()
        {
            isSuspended = true;
        }

        public virtual void OnPause()
        {
            isSuspended = true;
        }

        public virtual void OnResume()
        {
            isSuspended = false;
        }

        public virtual bool Update()
        {
            return true;
        }
	}
}