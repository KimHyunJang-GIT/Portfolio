using GameLogic.Datas;
using GameLogic.Management;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 
/// </summary>
public class UIHarvestDragObject : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private CanvasGroup mCanvasGroup;
    private Transform mDragParent;
    private Transform mCurrentParent;
    private Vector3 mStartPostion;

    public void SetData(Transform dragParent)
    {
        mDragParent = dragParent;
        mCurrentParent = transform.parent;
        mStartPostion = transform.localPosition;
        mCanvasGroup = GetComponent<CanvasGroup>();
    }

    void Awake()
    {
        mCanvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        mStartPostion = transform.localPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 상세 설명창 닫아야 한다.
        GridPlacementManager.Instance.SetHarvest(true);
        // 드래그 시작 시 마우스 오버 시점에 해당 UI가 활성화
        mCanvasGroup.blocksRaycasts = false;  // 다른 UI 요소에 의해 가려지지 않도록 설정
    }

    // 드래그 중에 호출
    public void OnDrag(PointerEventData eventData)
    {
        transform.SetParent(mDragParent);
        transform.position = Input.mousePosition;
    }

    // 드래그 끝날 때 호출
    public void OnEndDrag(PointerEventData eventData)
    {
        // 드래그가 끝나면 원래의 상태로 돌아감
        GridPlacementManager.Instance.SetHarvest(false);

        transform.SetParent(mCurrentParent);
        transform.localPosition = mStartPostion;
        mCanvasGroup.blocksRaycasts = true;
    }
}
