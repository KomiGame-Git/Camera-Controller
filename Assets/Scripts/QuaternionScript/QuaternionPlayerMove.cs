using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// アタッチされているGameObjectにRigidbodyを必須とする
[RequireComponent(typeof(Rigidbody))]
public class QuaternionPlayerMove : MonoBehaviour
{
    private Rigidbody rb;
    [Header("プレイヤー設定")]
    [SerializeField]
    private float moveSpeed = 5f;

    [Header("詳細設定")]
    [SerializeField, Tooltip("回転の補間時間")]
    private float rotationLerpTime = 0.1f;

    [Header("カメラ参照")]
    [SerializeField]
    private QuaternionCameraAnchor komiCameraAnchor;

    [Header("オブジェクト参照")]
    [SerializeField]
    private GameObject playerBody;
    [SerializeField]
    private GameObject moveDirection;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        // キー入力を取得
        Vector3 inputKeyDirection = Vector3.zero;
        if (Input.GetKey(KeyCode.W))
        {
            inputKeyDirection += Vector3.forward;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputKeyDirection += Vector3.back;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputKeyDirection += Vector3.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputKeyDirection += Vector3.right;
        }
        inputKeyDirection.Normalize();


        Transform anchorTransform = komiCameraAnchor.cameraPos.transform;
        Vector3 lookDirection = new Vector3(anchorTransform.forward.x, 0, anchorTransform.forward.z).normalized;

        // 移動方向オブジェクトの向きを更新
        moveDirection.transform.rotation = Quaternion.LookRotation(lookDirection);

        // cameraModeに応じてプレイヤーの向きを調整
        if (playerBody != null)
        {
            Quaternion a = playerBody.transform.rotation;
            Quaternion b = Quaternion.LookRotation(lookDirection);
            playerBody.transform.rotation = Quaternion.Lerp(a, b, Time.deltaTime / rotationLerpTime);
        }

        Vector3 moveDirectionWorld = moveDirection.transform.TransformDirection(inputKeyDirection);

        rb.MovePosition(rb.position + moveDirectionWorld * moveSpeed * Time.deltaTime);
    }
}
