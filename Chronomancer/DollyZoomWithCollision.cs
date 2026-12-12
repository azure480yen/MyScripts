using Unity.Cinemachine;
using UnityEngine;

public class DollyZoomWithCollision : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera vcam;
    [SerializeField] float zoomSpeed = 2f;
    [SerializeField] float minDistance = 1.5f;
    [SerializeField] float maxDistance = 6f;

    [SerializeField] LayerMask collisionMask;
    [SerializeField] Transform followTarget; // プレイヤー

    CinemachineFramingTransposer transposer;

    void Start()
    {
        transposer = vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
    }

    void LateUpdate()
    {
        float scroll = Input.mouseScrollDelta.y;

        if (Mathf.Abs(scroll) > 0.01f)
        {
            transposer.m_CameraDistance -= scroll * zoomSpeed;
            transposer.m_CameraDistance = Mathf.Clamp(transposer.m_CameraDistance, minDistance, maxDistance);
        }

        PreventCameraGoingThroughWallsOrGround();
    }

    void PreventCameraGoingThroughWallsOrGround()
    {
        // 現在のカメラ距離で「本来あるべきカメラ位置」を計算
        Vector3 desiredPos = followTarget.position
                             - vcam.transform.forward * transposer.m_CameraDistance;

        // プレイヤー → カメラ方向へレイキャスト
        Vector3 dir = desiredPos - followTarget.position;
        float dist = dir.magnitude;

        if (Physics.Raycast(followTarget.position, dir.normalized, out RaycastHit hit, dist, collisionMask))
        {
            // 壁や地面に当たった → カメラを手前に戻す
            float safeDist = hit.distance - 0.2f; // 少し余裕を持たせる
            safeDist = Mathf.Clamp(safeDist, minDistance, maxDistance);

            transposer.m_CameraDistance = safeDist;
        }
    }
}
