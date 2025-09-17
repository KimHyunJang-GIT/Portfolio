using UnityEngine;
using UnityEngine.AI;

namespace Portfolio.Extension
{
    #region 액터 확장 클래스

    /// <summary>
    /// 액터 확장 클래스
    /// </summary>
    public static class ActorExtension
    {
        /// <summary>
        /// 액터 네이비 에이전트 정보 기본값 설정
        /// </summary>
        /// <param name="navMeshAgent"></param>
        public static void SetDefaultAgent(this NavMeshAgent navMeshAgent, GameActor actor)
        {
            if (actor != null && navMeshAgent != null)
            {
                ActorAbility ability = actor.GetAbility();

                navMeshAgent.speed = ability.MoveSpeed;
                navMeshAgent.height = 2f;
                navMeshAgent.radius = 0.4f;
                navMeshAgent.acceleration = 0f;
                navMeshAgent.angularSpeed = 360f;                
                navMeshAgent.baseOffset = -0.05f;
                navMeshAgent.autoRepath = true;
                navMeshAgent.autoBraking = true;
                navMeshAgent.autoTraverseOffMeshLink = false;
                navMeshAgent.areaMask = 1 << NavMesh.GetAreaFromName("Walkable");
				//navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
                navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;

                // 회피우선순위 설정
                // NPC | 프랍 > 플레이어 > 보스 몬스터 > 일반몹
                navMeshAgent.avoidancePriority = 50 + (int)actor.ActorType;
                if (actor.IsMainPlayer())
                {
                    --navMeshAgent.avoidancePriority;
                }
            }
        }
        /// <summary>
        /// 액터 네이비 장애물 정보 기본값 설정
        /// </summary>
        /// <param name="navMeshObstacle"></param>
        public static void SetDefaultObstacle(this NavMeshObstacle navMeshObstacle)
        {
            if (navMeshObstacle != null)
            {
                navMeshObstacle.shape = NavMeshObstacleShape.Box;
                navMeshObstacle.center = new Vector3(0f, 0.3f, 0f);
				//navMeshObstacle.size = Vector3.one * 0.5f;
                navMeshObstacle.size = Vector3.one * 1.4f;
                navMeshObstacle.carving = true;
                navMeshObstacle.carvingMoveThreshold = 0.3f;
                navMeshObstacle.carvingTimeToStationary = 0.3f;
            }
        }
        /// <summary>
        /// 액터 이벤트 트리거용 박스 트리거 기본값 생성
        /// </summary>
        /// <param name="collider"></param>
        public static void SetDefaultCollider(this BoxCollider collider)
        {
            if (collider != null)
            {
                collider.isTrigger = true;
                collider.center = new Vector3(0f, 2f, 0f);
                Rigidbody rigBody = collider.gameObject.GetOrAddComponent<Rigidbody>();
                if (rigBody != null)
                {
                    rigBody.useGravity = false;
                    rigBody.isKinematic = true;
                }
            }
        }

        /// <summary>
        /// 액터 네이비 메쉬의 지전된 좌표의 높이값을 설정한다
        /// </summary>
        /// <param name="navMeshAgent"></param>
        public static Vector3 GetNavMeshOntoPos(this NavMeshAgent navMeshAgent, Vector3 origin)
        {
            NavMeshHit hit;
            if (navMeshAgent != null && navMeshAgent.Raycast(origin, out hit))
            {
                origin.y = hit.position.y;
            }
            return origin;
        }
    }

    #endregion

}