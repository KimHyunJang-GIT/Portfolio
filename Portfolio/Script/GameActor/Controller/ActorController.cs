using UnityEngine;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 액터 컨트롤러 컴포넌트 기본 클래스
/// </summary>
public class ActorController : MonoBehaviour
{
    public GameActor Actor
    {
        get { return mActor; }
    }
	protected GameActor mActor = null;

    protected Transform mTransform = null;
    protected MoveController mMoveController = null;
    protected WeaponController mWeaponController = null;
    protected ActionController mActionController = null;
	protected SkillController mSkillController = null;

    protected virtual void Awake()
	{
		mActor = gameObject.GetComponent<GameActor>();
	}

    /// <summary>
    /// 컨트롤러 초기화 함수
    /// </summary>
    /// <param name="actor"></param>
    public virtual void Init(GameActor actor)
	{	
		mActor = actor;

        mTransform = mActor.GetTransform();
		mMoveController = mActor.GetMoveController();
        mWeaponController = mActor.GetWeaponController();
        mActionController = mActor.GetActionController();
		mSkillController = mActor.GetSkillController();

        mActor.GetEvent<SceneLeaveEvent>()?.AddListener(OnSceneLeaveActor);
	}

    /// <summary>
    /// 장면에서 제거 될때 호출되는 이벤트
    /// </summary>
    protected virtual void OnSceneLeaveActor()
	{
		
	}
}
