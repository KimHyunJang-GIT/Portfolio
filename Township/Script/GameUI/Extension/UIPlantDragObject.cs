using GameLogic.Datas;
using GameLogic.Management;
using GameLogic.Message;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 
/// </summary>
public class UIPlantDragObject : MonoBehaviour, IPointerUpHandler, IPointerDownHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private WorkTable? mWorkTable;
    private CanvasGroup mCanvasGroup;
    private Transform mDragParent;
    private Transform mCurrentParent;
    private Vector3 mStartPostion;

    public void SetData(int index, Transform dragParent)
    {
        mDragParent = dragParent;
        mCurrentParent = transform.parent;
        mStartPostion = transform.localPosition;
        mWorkTable = TableManager.Instance.FindNullableData<WorkTable>(index);
        mCanvasGroup = GetComponent<CanvasGroup>();
    }

    void Awake()
    {
        mCanvasGroup = GetComponent<CanvasGroup>();
    }

    // 아이템 눌렀을때 상세 설명 나와야 한다.
    public void OnPointerDown(PointerEventData eventData)
    {
        UIPlantInfo.Show(mWorkTable.Value.index, transform.position);
        // 상세 설명창 보여줘야 한다.
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        UIManager.Instance.GetOrAddEvent<UIPlantInfoCloseMessage>()?.Invoke();
        // 상세 설명창 닫아야 한다.
    }

    // 드래그 시작 시 호출
    public void OnBeginDrag(PointerEventData eventData)
    {
        // 상세 설명창 닫아야 한다.
        if (mWorkTable.HasValue)
            GridPlacementManager.Instance.SetPlantingTable(mWorkTable.Value.index);

        // 드래그 시작 시 마우스 오버 시점에 해당 UI가 활성화
        mCanvasGroup.blocksRaycasts = false;  // 다른 UI 요소에 의해 가려지지 않도록 설정
    }

    // 드래그 중에 호출
    public void OnDrag(PointerEventData eventData)
    {
        transform.SetParent(mDragParent);
        transform.position = Input.mousePosition;

        UIManager.Instance.GetOrAddEvent<UIPlantInfoCloseMessage>()?.Invoke();
    }

    // 드래그 끝날 때 호출
    public void OnEndDrag(PointerEventData eventData)
    {
        // 드래그가 끝나면 원래의 상태로 돌아감
        if (mWorkTable.HasValue)
            GridPlacementManager.Instance.SetPlantingTable(-1);

        transform.SetParent(mCurrentParent);
        transform.localPosition = mStartPostion;
        mCanvasGroup.blocksRaycasts = true;
    }
}
