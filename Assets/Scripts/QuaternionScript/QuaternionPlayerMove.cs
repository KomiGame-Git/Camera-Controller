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
    private QuaternionCameraController cameraController;

    [Header("オブジェクト参照")]
    [SerializeField]
    private GameObject playerBody;
    [SerializeField]
    private GameObject moveDirectionObj;

    private Vector3 inputKeyDirection;
    private Vector3 moveDirection;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        // キー入力を取得
        Vector3 _inputKeyDirection = Vector3.zero;
        if (Input.GetKey(KeyCode.W))
        {
            _inputKeyDirection += Vector3.forward;
        }
        if (Input.GetKey(KeyCode.S))
        {
            _inputKeyDirection += Vector3.back;
        }
        if (Input.GetKey(KeyCode.A))
        {
            _inputKeyDirection += Vector3.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            _inputKeyDirection += Vector3.right;
        }
        _inputKeyDirection.Normalize();

        if (_inputKeyDirection != Vector3.zero)
        {
            inputKeyDirection = _inputKeyDirection;
        }

        Transform anchorTransform = cameraController.cameraPos.transform;

        if (cameraController.cameraMode == KomiCameraMode.FreePerson)
        {
            moveDirection = inputKeyDirection;
        }
        else
        {
            moveDirection = new Vector3(anchorTransform.forward.x, 0, anchorTransform.forward.z).normalized;
        }

        // 移動方向オブジェクトの向きを更新
        moveDirectionObj.transform.rotation = Quaternion.LookRotation(moveDirection);

        Vector3 moveDirectionWorld = Vector3.zero;
        if(cameraController.cameraMode == KomiCameraMode.FreePerson)
        {
            moveDirectionWorld = _inputKeyDirection;
        }
        else
        {
            moveDirectionWorld = moveDirectionObj.transform.TransformDirection(_inputKeyDirection);
        }

        rb.MovePosition(rb.position + moveDirectionWorld * moveSpeed * Time.deltaTime);
        
        // cameraModeに応じてプレイヤーの向きを調整
        if (playerBody != null)
        {
            Quaternion a = playerBody.transform.rotation;
            Quaternion b = Quaternion.LookRotation(moveDirection);
            playerBody.transform.rotation = Quaternion.Lerp(a, b, Time.deltaTime / rotationLerpTime);
        }
    }
}
