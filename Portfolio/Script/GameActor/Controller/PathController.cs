using System.Linq;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.AI;

using Portfolio.Utils;
using Portfolio.Extension;

/// <summary>
/// 액터 패스 컨트롤러
/// </summary>
public class PathController : ActorController
{
    private float mWayRadiusSqr = Math.SqrMag(0.2f);
	public float GetWayRadiusSqr() { return mWayRadiusSqr; }

    public bool IsOrderCyclic { get; set; } = false;
    public bool IsOrderDirection { get; set; } = true;

    private List<Transform> mWaypoints = null;
    
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
	public bool GetWayPoints() 
	{
		return !mWaypoints.IsNullOrEmpty();	
	}

    /// <summary>
    /// 패스 종점 도달 여부
    /// </summary>
    /// <returns></returns>
    public bool IsArriveEndPoint()
	{
        if (!GetWayPoints())
        {
            return true;
        }
        if (mCurWayIndex >= Mathf.Max(mWayLength - 1, 0))
        {
            return WayPointGoal;
        }
		return false;
	}

    private int mWayLength = 0;
    private int mCurWayIndex = 0;
    private int mNextWayIndex = 1;

    public bool WayPointGoal { get; private set; } = false;

    /// <summary>
    /// 넥스트 패스 인덱스
    /// </summary>
    public int NextWayIndex
    {
		set
		{
			int maxCount = mWayLength - 1;			
			mCurWayIndex = Mathf.Clamp(value - 1, 0, maxCount);
			mNextWayIndex = Mathf.Clamp(mCurWayIndex + 1, 0, maxCount);
			WayPointGoal = false;
		}
		get
		{
			return mNextWayIndex;
		}
	}

    // 패스 네이비 메쉬
    public NavMeshPath NavMeshPath { get; private set; }  = null;

    /// <summary>
    /// 패스 좌표 초기화
    /// </summary>
	public void ClearPathCorners()
	{
        if (NavMeshPath != null)
        {
            NavMeshPath.ClearCorners();
        }
	}

    /// <summary>
    /// 액터 객체 초기화
    /// </summary>
    /// <param name="actor"></param>
    public override void Init(GameActor actor)
	{
		base.Init(actor);

		mCurWayIndex = 0;
		mNextWayIndex = 1;
		NavMeshPath = new NavMeshPath();

		if(IsOrderDirection == false)
        {
			int randomWay = (int)Mathf.Floor(Random.value * (float)mWayLength);
			//Checking to make sure that the waypoint length is more than 1
			if (mWayLength > 1)
            {
                //Use Random Index
                while (mCurWayIndex == randomWay)
                {
                    randomWay = (int)Mathf.Floor(Random.value * (float)mWayLength);
                }
			}
			mNextWayIndex = randomWay;
		}
	}

    /// <summary>
    /// 장면에서 제거 될때 호출되는 이벤트
    /// </summary>
    protected override void OnSceneLeaveActor()
	{
		if (NavMeshPath != null)
        {
			NavMeshPath.ClearCorners();
			NavMeshPath = null;
		}
		base.OnSceneLeaveActor();
	}

    /// <summary>
    /// 패스의 시작 위치를 얻는다
    /// </summary>
    /// <returns></returns>
    public Vector3 GetFirstPoint()
	{
        if (mWaypoints.IsNullOrEmpty())
        {
            return mTransform.position;
        }
		return mWaypoints[0].position;
	}

	public Vector3 GetDirection()
	{
		if (mWaypoints.IsNullOrEmpty())
        {			
			DLogger.Error($"PathController.GetDirection() : GetDirection Waypoint is error!");
			return mTransform.forward;
		}

		Vector3 actorPostion = mTransform.position;
		Vector2 p1 = new Vector2(actorPostion.x, actorPostion.z);
		Vector2 p2 = new Vector2(mWaypoints[mNextWayIndex].position.x,
			mWaypoints[mNextWayIndex].position.z);
		
		if ((p1 - p2).sqrMagnitude <= GetWayRadiusSqr()) 
		{
			if (!WayPointGoal) 
			{
				WayPointGoal = true;
				mCurWayIndex = mNextWayIndex;
				if (IsOrderDirection == true)
				{
					if (IsOrderCyclic)
					{
						mNextWayIndex = (mNextWayIndex + 1) % mWayLength;
					}
					else
					{
						mNextWayIndex = Mathf.Clamp(mNextWayIndex + 1, 0, mWayLength - 1);
					}
				}
				else
				{
					int int_randomWay = (int)Mathf.Floor(Random.value * (float)mWayLength);
					//Checking to make sure that the waypoint length is more than 1
					if (mWayLength > 1)
					{
						//Use Random Index
						while (mCurWayIndex == int_randomWay)
						{
							int_randomWay = (int)Mathf.Floor(Random.value * (float)mWayLength);
						}
					}
					mNextWayIndex = int_randomWay;
				}
			}
		}
		else 
		{
			WayPointGoal = false;
		}		

		actorPostion.y = mWaypoints[mNextWayIndex].position.y;
		return (mWaypoints[mNextWayIndex].position - actorPostion).normalized;
	}
	
    /// <summary>
    /// 현재 패스 위치 얻기
    /// </summary>
    /// <returns></returns>
	public Vector3 GetPosition()
	{
        if (mWaypoints.IsNullOrEmpty())
        {
            DLogger.Error($"PathController.GetPosition() : GetDirection Waypoint is error!");
			return mTransform.position;
		}

		Vector3 actorPostion = mTransform.position;
		Vector2 p1 = new Vector2(actorPostion.x, actorPostion.z);
		Vector2 p2 = new Vector2(mWaypoints[mNextWayIndex].position.x,
			mWaypoints[mNextWayIndex].position.z);

		if ((p1 - p2).sqrMagnitude <= GetWayRadiusSqr())
		{
			//Only check once when the AI hit the way point
			if (!WayPointGoal)
			{
				WayPointGoal = true;
				//Update the current way index
				mCurWayIndex = mNextWayIndex;
				//Get Direction by order
				if (IsOrderDirection == true)
				{
					//Get the next way index
					if (IsOrderCyclic)
					{
						mNextWayIndex = (mNextWayIndex + 1) % mWayLength;
					}
					else
					{
						mNextWayIndex = Mathf.Clamp(mNextWayIndex + 1, 0, mWayLength - 1);
					}
				}
				else
				{
					int int_randomWay = (int)Mathf.Floor(Random.value * (float)mWayLength);
					//Checking to make sure that the waypoint length is more than 1
					if (mWayLength > 1)
					{
						//Use Random Index
						while (mCurWayIndex == int_randomWay)
						{
							int_randomWay = (int)Mathf.Floor(Random.value * (float)mWayLength);
						}
					}
					mNextWayIndex = int_randomWay;
				}
			}
		}
		else
		{
			WayPointGoal = false;
		}		
	
		return mWaypoints[mNextWayIndex].position;
	}

    /// <summary>
    /// 주어진 좌표와 가장 가까운 패스노드를 찾아 next 인덱스를 설정한다
    /// </summary>
    /// <param name="position"></param>
    public void SetNearestWayPoint(Vector3 position)
    {		
		int nearestIndex = -1;
		float nearestDist = Mathf.Infinity;
		float sqrMagnitude = 0f;

		Vector3 dist = Vector3.zero;
		for (int i=1; i<mWayLength; ++i)
        {
			dist = mWaypoints[i].position - position;
			dist.y = 0f;
			// 가장 가까운 노드로 업데이트 한다
			sqrMagnitude = dist.sqrMagnitude;
			if (nearestDist > sqrMagnitude)
            {
				nearestDist = sqrMagnitude;
				nearestIndex = i;
			}
		}
		// 인덱스 변경 적용
		if (nearestIndex > -1) 
		{ 
			if (nearestIndex + 1 < mWayLength)
            {
				Vector3 p1 = mWaypoints[nearestIndex].position;
				Vector3 p2 = mWaypoints[nearestIndex + 1].position;
                if (Math.BetweenPlaneSide(p1, p2, position))
                {
                    ++nearestIndex;
                }
			}
			NextWayIndex = nearestIndex;
		}
	}

    /// <summary>
    /// 패스 파인드를 위치를 넘겨준다
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public Vector3[] FindPath(Vector3 position)
	{
		if (NavMeshPath == null)
        {
			DLogger.Log("PathController.FindPath() : FindPath is null !");
			return null;
		}		
		NavMeshPath.ClearCorners();
		NavMesh.CalculatePath(mTransform.position, position, NavMesh.AllAreas, NavMeshPath);
		return NavMeshPath.corners;
	}

    /// <summary>
    /// 주어진 목적지의 패스경로의 마지막 위치를 넘긴다
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public Vector3 FindPathEndPoint(Vector3 position)
	{
		var corners = FindPath(FindSamplePosition(position, 1f)); // 10miter
		if (!corners.IsNullOrEmpty())
        {
			return corners[corners.Length-1];
		}
		return FindSamplePosition(position, 10f); // 100miter
	}

    /// <summary>
    /// 패스 파인트 방향을 넘겨준다
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public Vector3 FindPathDir(Vector3 position)
	{
		if (NavMeshPath == null)
        {
			DLogger.Log("PathController.FindPathDir() : NavMeshPath is null !");
			position = position - mTransform.position;
			position.y = 0f;
			return position.normalized;
		}		
		NavMeshPath.ClearCorners();
		NavMesh.CalculatePath (mTransform.position, position, NavMesh.AllAreas, NavMeshPath);

		Vector3 dir = position - mTransform.position;
		if (NavMeshPath.corners.Length >= 2)
        {
			dir = NavMeshPath.corners [1] - mTransform.position;
			if (dir.sqrMagnitude < Mathf.Epsilon)
            {
				if (NavMeshPath.corners.Length >= 3)
					dir = NavMeshPath.corners [2] - mTransform.position;
			}
		}
		dir.y = 0f;
		return dir.normalized;
	}

    /// <summary>
    /// 다른 컨트롤러의 데이터를 복사한다
    /// </summary>
    /// <param name="other"></param>
    public virtual void Copy(PathController other)
	{
		if (other != null)
        {
			NextWayIndex = other.NextWayIndex;
			WayPointGoal = other.WayPointGoal;
		}
	}

    /// <summary>
    /// 패스 파인드 근접 위치를 넘겨준다
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    static public Vector3 FindClosestEdge(Vector3 position)
	{
		NavMeshHit hit;
		if (NavMesh.FindClosestEdge(position, out hit, NavMesh.AllAreas))
        {
			return hit.position;
		}
		return position;
	}

    /// <summary>
    /// 범위내 근점점을 넘겨준다
    /// </summary>
    /// <param name="position"></param>
    /// <param name="maxDistance"></param>
    /// <returns></returns>
    static public Vector3 FindSamplePosition(Vector3 position, float maxDistance)
	{
		NavMeshHit hit;
		if (NavMesh.SamplePosition(position, out hit, maxDistance, NavMesh.AllAreas))
        {
			return hit.position;
		}
		return position;
	}

	/// <summary>
	/// 레이를 사용해서 메쉬에 부딪힌 포지션을 넘겨준다.
	/// </summary>
	/// <param name="position"></param>
	/// <param name="maxDistance"></param>
	/// <returns></returns>
	static public Vector3 FindRayCast(Vector3 sourcePosition, Vector3 targetPosition)
	{
		NavMeshHit hit;
		if (NavMesh.Raycast(sourcePosition, targetPosition, out hit, NavMesh.AllAreas))
		{
			return hit.position;
		}

		return targetPosition;
	}
}
