#define RADIUS2SCALE

using UnityEngine;

using Portfolio.Utils;
using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 동적회피 이동 컨트롤러 컴포넌트
/// </summary>
public class RVOMovement : MoveController
{		
//	const int RAND_MAX = 0x7fff;

	public bool mActiveRVO = true;
	public bool mFreezeRVO = false;
	float mIntervalAngle = 0f;

	Vector3 mVelocity;
	Vector3 mPreferredVelocity;

	RVO.RVOAgent mAgent = null;
	PathController mPathController = null;

	public override void Init(GameActor actor)
	{
		base.Init (actor);

		mPathController = mActor.GetPathController();
		if (RVO.Simulator.Instance != null)
        {
			mAgent = new RVO.RVOAgent();
			mAgent.MaxSpeed = mActor.GetAbility().MoveSpeed;
			mAgent.moveLayer = 0;
			mAgent.Position = new RVO.Vector2(mTransform.position.x, mTransform.position.z);
			// 액터 타입에 따른 바운드 크기 설정
			if (mActor.ActorType == ActorType.Player) 
			{
				mActor.GetEvent<PlayerChangeEvent>()?.AddListener(OnPlayerChange);

				if (mActor.IsMainPlayer())
					mAgent.Radius = mActor.Radius * 1.1f;
				else
					mAgent.Radius = mActor.Radius * 0.9f;//0.9f;
			}
			else
			{
				if (mActor.ActorType == ActorType.Monster)
					mAgent.Radius = mActor.Radius * 1.2f;
				else 
					mAgent.Radius = mActor.Radius * 0.8f;//0.8f;
			}
#if RADIUS2SCALE
            if (mTransform.localScale.x != 1f)
            {
                mAgent.Radius *= mTransform.localScale.x;
            }
#endif
            if (mActor.GetAbility() != null && mActor.GetAbility().MoveSpeed == 0f)
            {
				mFreezeRVO = true;
				mAgent.Position = Unity2RVOVector (mTransform.position);
				mAgent.PreferredVelocity = Unity2RVOVector (mTransform.forward);
			}

			RVO.Simulator.Instance.addAgent(mAgent);
		}
	}

	override protected void Update()
	{
        if (mActor == null || mActor.IsDontMove())
        {
            return;
        }
        if (mAgent != null && IsAnimatorMove == false && mActor.IsPathNavMove())
        {
			if (Mathf.Abs(MoveSpeed) < Mathf.Epsilon && mMoveDir.sqrMagnitude > Mathf.Epsilon)
            {
				// 회전 정보 갱신
				if (mTurningSmoothing > Mathf.Epsilon)
				{
					Quaternion q1 = transform.rotation;
					Quaternion q2 = Quaternion.LookRotation(mMoveDir);
					// TODO : 동기화 임시 주석
					if (mActor.IsBot())
					{
						mTransform.rotation = Quaternion.Slerp(q1, q2, mTurningSmoothing * Time.deltaTime);
					}
				}
				mAgent.Position = Unity2RVOVector(mTransform.position);
				mAgent.PreferredVelocity = Unity2RVOVector(mMoveDir);
			}
			if (Mathf.Abs(MoveSpeed) > Mathf.Epsilon)
            {
				Vector3 RVOVec = MoveAgent(mMoveDir, MoveSpeed);
				if (RVOVec.sqrMagnitude > 0f)
                {
					mTransform.position += (RVOVec * Time.deltaTime);
				}
            }

            mAgent.Position = Unity2RVOVector(mTransform.position);
		}
		else
		{
			base.Update();
		}
	}

	Vector3 MoveAgent(Vector3 moveVel, float moveSpeed)
    {		
		if (mActiveRVO)
			mVelocity = RVO2UnityVector(mAgent.TargetVelocity);
		else 
			mVelocity = mPreferredVelocity;

		mVelocity.y = 0f;
		Vector3 movePosition = mTransform.position;
		movePosition += mVelocity.normalized * (moveSpeed * Time.deltaTime); // velocity is in (m/s)
		if (mPathController != null)
        {
            //float velocityMagnitude = velocity.magnitude;
            Vector3 pathVelDir = mPathController.FindPathDir(movePosition);
            mVelocity = pathVelDir.normalized * moveSpeed;//velocityMagnitude;

            movePosition = mTransform.position;
            movePosition += (mVelocity.normalized * moveSpeed) * Time.deltaTime;
        }

        // RVO 이전, 위치 업데이트 이후에 갱신한다
        mPreferredVelocity = moveVel.normalized * moveSpeed;
//		float angle = (float)Random.Range (0, RAND_MAX) * 2.0f * Mathf.PI / RAND_MAX;
//		float dist = (float)Random.Range (0, RAND_MAX) * 0.0001f / RAND_MAX;
//		Vector3 distVec = dist * new Vector3 (Mathf.Cos (angle), 0f, Mathf.Sin (angle));
//		preferredVelocity += distVec;

		// Face same direction as velocity
		if (mVelocity.sqrMagnitude > Mathf.Epsilon)
        {
			Quaternion targetRotation = Quaternion.LookRotation (mVelocity);
			//if (targetRotation != mTransform.rotation) 
			{
				float deltaAngle = Vector3.Angle(mTransform.forward, mVelocity);				
				float factor = Time.deltaTime < float.Epsilon ? 0f : Time.deltaTime / (Time.deltaTime + 0.12f); // 0.0f = snap, +infinity = don't move
				
				if (Mathf.Abs(deltaAngle - mIntervalAngle) < 45f)
                    factor = Time.deltaTime < float.Epsilon ? 0f : Time.deltaTime / (Time.deltaTime + 0.25f); // 0.0f = snap, +infinity = don't move

				// TODO : 동기화 임시 주석
				if (mActor.IsBot())
				{
					mTransform.rotation = Quaternion.Slerp(mTransform.rotation, targetRotation, factor);		
				}
				mIntervalAngle = deltaAngle;
				if (mPreferredVelocity.sqrMagnitude > Mathf.Epsilon)
                {
//					factor = Time.deltaTime < float.Epsilon ? 0f : Time.deltaTime / (Time.deltaTime + 0.02f);
					factor = Time.deltaTime < float.Epsilon ? 0f : Time.deltaTime / (Time.deltaTime + 0.01f);
					Quaternion preferredRotation = Quaternion.Slerp (Quaternion.LookRotation (mPreferredVelocity), targetRotation, factor);		
					mPreferredVelocity = preferredRotation * Vector3.forward;
					mPreferredVelocity = mPreferredVelocity.normalized * moveSpeed;
				}
			}
		}

//		mAgent.Position = Unity2RVOVector(movePosition);
		mAgent.PreferredVelocity = Unity2RVOVector(mPreferredVelocity);
		return mVelocity;
	}

    /// <summary>
    /// 장면에서 제거 될때 호출되는 이벤트
    /// </summary>
    protected override void OnSceneLeaveActor()
	{
		// 시뮬레이터에서 에이전트 제거
		if (mAgent != null)
        {
            if (RVO.Simulator.Instance != null)
            {
                RVO.Simulator.Instance.removeAgent(mAgent);
            }
			mAgent = null;
		}
		base.OnSceneLeaveActor();
	}

    /// <summary>
    /// 액터 사망 이벤트
    /// </summary>
    /// <param name="deadEventData"></param>
    void OnDeadEvent()
	{
        if (mAgent != null)
        {
            if (RVO.Simulator.Instance != null)
            {
                RVO.Simulator.Instance.removeAgent(mAgent);
            }
        }       
	}

#if UNITY_EDITOR

	void OnDrawGizmos()
    {
        if (mActor == null || !mActor.IsActive())
        {
            return;
        }
		
		if (mAgent != null)
        {
			Vector3 position = mTransform.position;
			Gizmos.color = Color.red;
			Gizmos.DrawLine (position, position + mVelocity);
			DrawGizmos.DrawCircle (position, mAgent.Radius);

			Gizmos.color = Color.green;
			position = mTransform.position + Vector3.up;
			Gizmos.DrawLine (position, position + mPreferredVelocity);
		}
	}

#endif

    /// <summary>
    /// 부활시 에이전트 재등록
    /// </summary>
    /// <param name="resurrectData"></param>
    protected override void OnResurrect()
	{
		base.OnResurrect();

        if (mAgent != null)
        {
            RVO.Simulator.Instance.addAgent(mAgent);
        }
	}

    /// <summary>
    /// 메인 플레이어 교체 이벤트
    /// </summary>
    /// <param name="isMainPlayer"></param>
    void OnPlayerChange(bool isMainPlayer)
	{
		if (mAgent != null)
        {
			// 메인 플레이어 바운드 크기 설정
			if (isMainPlayer)
				mAgent.Radius = mActor.Radius * 1.1f;//* 1.1f;
			else
				mAgent.Radius = mActor.Radius * 0.9f;//0.9f;
#if RADIUS2SCALE
            if (mTransform.localScale.x != 1f)
            {
                mAgent.Radius *= mTransform.localScale.x;
            }
#endif
		}
	}

	static protected Vector3 RVO2UnityVector(RVO.Vector2 v) { return new Vector3(v.x_, 0f, v.y_); }
	static protected RVO.Vector2 Unity2RVOVector(Vector3 v) { return new RVO.Vector2(v.x, v.z); }
}