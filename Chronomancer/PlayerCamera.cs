using UnityEngine;
using Unity.Cinemachine;

//プレイヤーを追うカメラ（ホイールのズーム・壁よけ・感度）
public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera vcam;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private float maxDistance = 6f;
    [SerializeField] private LayerMask collisionMask; //カメラの当たり判定に使うレイヤー
    [SerializeField] private Transform followTarget; //カメラが追う位置
    [SerializeField] private float cameraRadius = 0.25f; //カメラの当たり判定の半径
    [SerializeField] private float wallMargin = 0.2f; //壁との間に空ける距離
    [SerializeField] private float minCollisionDistance = 0.3f; //壁が近いときに寄れる最短距離

    private CinemachineFramingTransposer transposer;
    private float zoomDistance; //ホイールで決めたカメラの距離
    private float defaultZDamping; //Virtual Camera のもとの Z ダンピング

    private void Start()
    {
        if (vcam != null)
        {
            transposer = vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
        }

        if (transposer != null)
        {
            zoomDistance = Mathf.Clamp(transposer.m_CameraDistance, minDistance, maxDistance);
            defaultZDamping = transposer.m_ZDamping;
        }

        //タイトルの OPTION や ESC の設定で決めたカメラの感度を、どのシーンでも使う
        if (vcam != null)
        {
            CinemachinePOV pov = vcam.GetCinemachineComponent<CinemachinePOV>();
            if (pov != null)
            {
                pov.m_VerticalAxis.m_MaxSpeed = PlayerPrefs.GetFloat("SENS_X", pov.m_VerticalAxis.m_MaxSpeed);
                pov.m_HorizontalAxis.m_MaxSpeed = PlayerPrefs.GetFloat("SENS_Y", pov.m_HorizontalAxis.m_MaxSpeed);
            }
        }

        //カメラの判定の起点
        if (followTarget == null)
        {
            if (vcam != null && vcam.Follow != null)
            {
                followTarget = vcam.Follow;
            }
            else
            {
                followTarget = this.transform;
            }
        }
    }

    private void LateUpdate()
    {
        UpdateCameraZoom();
    }

    private void UpdateCameraZoom()
    {
        if (transposer == null)
        {
            return;
        }

        float scroll = Input.mouseScrollDelta.y;

        //ホイールで変えるのは「ズームの距離」だけ
        if (Mathf.Abs(scroll) > 0.01f)
        {
            zoomDistance -= scroll * zoomSpeed;
            zoomDistance = Mathf.Clamp(zoomDistance, minDistance, maxDistance);
        }

        //毎フレーム、壁に当たらない距離を計算してカメラに入れる
        transposer.m_CameraDistance = GetSafeCameraDistance();
    }

    private float GetSafeCameraDistance()
    {
        //追っている位置 → カメラ方向へ、カメラの大きさの球を飛ばす
        Vector3 origin = followTarget.position;
        Vector3 dir = -vcam.transform.forward;
        float checkDist = zoomDistance + wallMargin;
        RaycastHit hit;

        float safeDist = zoomDistance;
        bool blocked = false;

        if (Physics.SphereCast(origin, cameraRadius, dir, out hit, checkDist, collisionMask, QueryTriggerInteraction.Ignore))
        {
            //壁や地面、物に当たった → カメラを手前に寄せる
            if (hit.distance - wallMargin < safeDist)
            {
                safeDist = hit.distance - wallMargin;
            }
            blocked = true;
        }

        //細い線でも確認する
        if (Physics.Raycast(origin, dir, out hit, checkDist, collisionMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.distance - wallMargin < safeDist)
            {
                safeDist = hit.distance - wallMargin;
            }
            blocked = true;
        }

        //壁に当たっている間は Z のダンピングを 0 にして、遅れて壁に入り込まないようにする
        if (blocked)
        {
            transposer.m_ZDamping = 0f;
        }
        else
        {
            transposer.m_ZDamping = defaultZDamping;
        }

        //ズームの最小距離より近くまで寄れる
        safeDist = Mathf.Clamp(safeDist, minCollisionDistance, zoomDistance);
        return safeDist;
    }
}
