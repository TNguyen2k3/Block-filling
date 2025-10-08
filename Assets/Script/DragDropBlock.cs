using UnityEngine;
using DG.Tweening;
public class DragDropBlock : MonoBehaviour
{
    [Header("Refs")]
    public JellyBlock BlockData;           // dữ liệu block (model) - gán khi spawn
    public GameManager GridManager;        // gán reference (Inspector hoặc runtime)
    public BlockSpawner BlockSpawner;      // gán spawner để báo khi đặt thành công

    [Header("Drag settings")]
    public LayerMask raycastLayer = ~0;
    public float pickZ; // distance from camera for ScreenToWorld (tweak)

    Vector3 startWorldPos;
    Vector3 pointerOffset;
    bool dragging;
    Camera mainCam;

    void Awake()
    {
        // Debug.Log($"Awake DragDropBlock {GetInstanceID()} with BlockData={(BlockData == null ? "null" : BlockData.GetHashCode().ToString())}");
    }



    void Start()
    {
        
        mainCam = Camera.main;
        pickZ = mainCam.WorldToScreenPoint(transform.position).z;   
        startWorldPos = transform.position;
        // Debug.Log($"Start DragDropBlock {GetInstanceID()} with BlockData={(BlockData == null ? "null" : BlockData.GetHashCode().ToString())}");
    
    }

    void Update()
    {
        // MOBILE TOUCH (single touch)
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
            {
                TryBeginDrag(t.position);
            }
            else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
            {
                if (dragging) DragTo(t.position);
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                if (dragging) EndDrag(t.position);
            }

            return; // don't fallthrough to mouse in mobile
        }

        // MOUSE (for editor)
        if (Input.GetMouseButtonDown(0))
        {
            TryBeginDrag(Input.mousePosition);
        }
        else if (Input.GetMouseButton(0) && dragging)
        {
            DragTo(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0) && dragging)
        {
            EndDrag(Input.mousePosition);
        }
    }

    void TryBeginDrag(Vector2 screenPos)
    {
        Ray r = mainCam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(r, out RaycastHit hit, 100f, raycastLayer))
        {
            // Debug.Log($"Hit {hit.collider.gameObject.name}, parent={hit.collider.transform.root.name}");

            // // In ra GameObject chứa script DragDropBlock
            // Debug.Log($"Block container={transform.name}, unityID={transform.GetInstanceID()}");

            // // In ra dữ liệu của BlockData (với UniqueId riêng)
            // Debug.Log($"BlocksubshapeCount={BlockData.SubShapes.Count}");

            if (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform))
            {
                BeginDrag(screenPos);
            }
        }
    }

    void BeginDrag(Vector2 screenPos)
    {
        dragging = true;
        startWorldPos = transform.position;

        Vector3 worldPoint = ScreenToWorld(screenPos, pickZ);
        pointerOffset = transform.position - worldPoint;

        // play jiggle while dragging (small repeated)
        PlayJellyJiggle();
    }

    void DragTo(Vector2 screenPos)
    {
        Vector3 worldPoint = ScreenToWorld(screenPos, pickZ);
        transform.position = worldPoint + pointerOffset;
    }

    void EndDrag(Vector2 screenPos)
    {
        dragging = false;

        // compute target grid pos
        Vector2Int gridPos = GridManager.WorldToGrid(transform.position);

        if (GridManager.CheckValidDrop(BlockData, gridPos))
        {
            // Debug.Log($"Before PlaceBlock: {BlockData.SubShapes.Count} subshapes, instanceID={BlockData.GetHashCode()}");
            // place and snap
            GridManager.PlaceBlock(BlockData, gridPos, gameObject);

            // confirm animation
            PlayJellyConfirm();

            // notify spawner to replenish (spawner should accept GameObject ref)
            if (BlockSpawner != null) BlockSpawner.OnBlockPlaced(this.gameObject);

            // disable dragging behavior or remove script if you don't want it draggable anymore
            Destroy(this); // optional: remove drag component
        }
        else
        {
            
            Debug.Log("Invalid drop position" + gridPos);
            // fail -> play fail jiggle then return
            PlayJellyFail();
            transform.DOMove(startWorldPos, 0.35f).SetEase(DG.Tweening.Ease.OutBack);
        }
    }

    Vector3 ScreenToWorld(Vector2 screenPos, float z)
    {
        Vector3 mp = new Vector3(screenPos.x, screenPos.y, z);
        return mainCam.ScreenToWorldPoint(mp);
    }

    // --- Animations (DOTween) ---
    public void PlayJellyJiggle()
    {
        transform.DOScale(new Vector3(1.08f, 0.92f, 1f), 0.12f).SetLoops(2, LoopType.Yoyo);
    }

    public void PlayJellyConfirm()
    {
        transform.DOScale(new Vector3(1.15f, 0.85f, 1f), 0.18f).SetLoops(2, LoopType.Yoyo);
    }

    public void PlayJellyFail()
    {
        transform.DOShakeScale(0.28f, 0.15f);
    }
}
