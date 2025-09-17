using UnityEngine;

/// <summary>
/// 액터오브젝트 서버 동기화 이동컨트롤러 컴포넌트
/// </summary>
public class RemoteMovement : MoveController
{
	public override void Init(GameActor actor)
	{
		base.Init(actor);
	}

	override protected void Update()
	{
        if (mTransform == null)
        {
            return;
        }
		base.Update();
	}
}