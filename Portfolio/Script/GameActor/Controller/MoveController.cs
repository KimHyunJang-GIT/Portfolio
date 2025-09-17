using UnityEngine;
using UnityEngine.AI;

using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 액터 오브젝트 이동컨트롤러 컴포넌트
/// </summary>
public class MoveController : ActorController
{
    protected bool mAimingMode = false;
    protected bool mIsGravity = false;		    // 중력가속도 적용여부
	protected float mTurningSmoothing = 10f;    // 회전 factor
    protected Animator mAnimator = null;

	public Vector3 MoveDir
	{
		get { return mMoveDir; }
		set 
		{
			mMoveDir = value; 
			if (mMoveDir.sqrMagnitude > Mathf.Epsilon)
				mMoveDir.Normalize();
		}
	}
    protected Vector3 mMoveDir = Vector3.zero;	// 이동방향벡터

    public Vector3 FaceDir
	{
		get { return mFaceDir; }
    }
	Vector3 mFaceDir = Vector3.zero;
    //Vector3 mFocusPos = Vector3.zero;
    //bool mFocusing = false;

    // 이동속도
    public float MoveSpeed
    {
        get { return mMoveSpeed; }
    }
    float mMoveSpeed = 0f;

    // 에니메이션 이동 처리
    public bool IsAnimatorMove { get; set; } = false;

	/// <summary>
	/// 타겟 락온 방향 설정
	/// </summary>
	/// <param name="dir"></param>
	public void SetFaceDir(Vector3 dir)
    {
		if (mActor.Conditions.HasCondition(ActorConditionType.DontRotate))
		{
			return;
		}
        //if (mFocusing)
        //{
        //    return;
        //}
        mFaceDir = dir;
    }


    //public void SetFocusPos(Vector3 targetPos, bool focusing)
    //{
    //    mFocusing = focusing;
    //    mFocusPos = targetPos;
    //    if (focusing)
    //    {
    //        mFaceDir = (targetPos - mActor.GetPosition()).ToXZ().normalized;
    //        // TODO: Input Direction 추가. Test:이동->정지->공격->덤블링
    //        if (mMoveSpeed == 0f)
    //        {
    //            mMoveDir = mFaceDir;
    //        }
    //    }
    //}


    /// <summary>
    /// 
    /// </summary>
    /// <param name="actor"></param>
	public override void Init(GameActor actor)
	{
		base.Init(actor);
		
		mMoveSpeed = 0f;	

		Rigidbody rigBody = mActor.GetComponent<Rigidbody> ();
		if (rigBody != null) {
			rigBody.useGravity = false;
			rigBody.isKinematic = true;
		}

		ActionController actionController = mActor.GetActionController();
		if (actionController != null)
			mAnimator = actionController.GetAnimator();
	}


	/// <summary>
	/// 부활시 에이전트 등록
	/// </summary>
	/// <param name="param"></param>
	protected virtual void OnResurrect()
    {
		if (mActor != null && mActor.GetNavAgent() != null)
		{
			NavMeshAgent agent = mActor.GetNavAgent();
			// 위치이동 하기전에 NavAgent를 비활성 해준다.
			agent.enabled = false;
			Move(0, Vector3.zero);
			// 위치이동후 NavAgent를 활성 해준다.
			agent.enabled = true;
		}
	}

    /// <summary>
    /// 
    /// </summary>
	protected virtual void Update()
	{
        if (mActor == null || mActor.IsDontMove())
        {
            return;
        }

        // 회전 정보 갱신
        if (mTurningSmoothing > Mathf.Epsilon && mMoveDir.sqrMagnitude > 0f)
        {
			// TODO : 동기화 임시 주석
			if (mActor.IsBot())
			{
                Quaternion q1 = transform.rotation;
                Quaternion q2 = Quaternion.LookRotation(mMoveDir);
                mTransform.rotation = Quaternion.Slerp(q1, q2, mTurningSmoothing * Time.deltaTime);
            }
        }

        // 위치 정보 갱신
        if (Mathf.Abs(MoveSpeed) > Mathf.Epsilon)
        {
			if (mActor.Conditions.HasCondition(ActorConditionType.DontMove) == false)
			{
                Vector3 velocity = mMoveDir * MoveSpeed;
                mTransform.position += (velocity * Time.deltaTime);
            }
        }
    }

	/// <summary>
	/// 이동방향에 따른 하체 블렌딩
	/// </summary>
    void FixedUpdate()
    {
		if (mActor is BattlePlayer)
        {
			Vector3 desiredDirection = mFaceDir;
			if (mMoveDir.sqrMagnitude > Mathf.Epsilon)
			{
                desiredDirection = mMoveDir;
			}
			AnimateThePlayer(desiredDirection);
        }	
    }

    void AnimateThePlayer(Vector3 desiredDirection)
	{
		//if (!playerAnimator)
		//	return;

		if (mMoveSpeed > 0f)
		{
            Vector3 movement = new Vector3(desiredDirection.x, 0f, desiredDirection.z);
            float forw = Vector3.Dot(movement, transform.forward);
            float stra = Vector3.Dot(movement, transform.right);
            mAnimator.SetFloat("Forward", forw);
            mAnimator.SetFloat("Strafe", stra);
        }
		else
		{
            mAnimator.SetFloat("Forward", 0);
            mAnimator.SetFloat("Strafe", 0);
        }
    }

    /// <summary>
    /// 액터 이동 정보 설정
    /// </summary>
    /// <param name="speed"></param>
    /// <param name="vel"></param>
    public void Move(float speed, Vector3 vel)
	{
		MoveDir = vel;
        mMoveSpeed = speed;
        //if (mAimingMode == false)
        //{
        //    SetFaceDir(vel);
        //}

#if USE_QUADTREED
		if (qtManager != null)
			qtManager.Move(myTransform, myTransform.position + (mMoveDir));
#endif
    }


    /// <summary>
    /// 에니메이터 루트모션 콜백 함수
    /// </summary>
    protected virtual void OnAnimatorMove()
	{   
		if (IsAnimatorMove == false)
        {
			return;
		}
		if (mAnimator != null)
			mTransform.position = mAnimator.rootPosition;
	}

	public void Stop() => mMoveSpeed = 0f;					// 액터 이동 정지
}