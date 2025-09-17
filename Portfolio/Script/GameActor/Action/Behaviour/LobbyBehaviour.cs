using UnityEngine;


public class LobbyBehaviour : StateMachineBehaviour
{	
	// 액션파라메터 해쉬키
	static readonly protected int ActionCodeHash = Animator.StringToHash("ActionCode");
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	}
}
