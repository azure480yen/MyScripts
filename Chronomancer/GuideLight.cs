using UnityEngine;
using UnityEngine.AI;

//探索中のプレイヤーを目的地まで案内する光の粒
public class GuideLight : MonoBehaviour
{
    //案内する場所1つ分のデータ
    [System.Serializable]
    public class GuidePoint
    {
        public string Memo; //どこの場所かのメモ
        public Transform Point; //目指す場所
        public string DoneFlag; //このフラグが立っていたら、この場所は終わり
        public bool SetFlagWhenArrive; //プレイヤーが着いたら DoneFlag を立てる
    }

    [Header("プレイヤーと目的地")]
    [SerializeField] private Transform player; //プレイヤー
    [SerializeField] private GuidePoint[] guidePoints; //案内する場所
    [SerializeField] private float arriveDistance = 4f; //この距離まで近づいたら着いたことにする

    [Header("光の粒")]
    [SerializeField] private GameObject sparkPrefab; //目的地へ走りながら星を落とす光
    [SerializeField] private float sparkInterval = 0.35f; //光を出す間隔
    [SerializeField] private float sparkLifeTime = 9f; //出した光が消えるまでの時間
    [SerializeField] private float sparkDrop = 0f; //プレイヤーの位置からどれだけ下から出すか

    private bool[] reached; //プレイヤーが着いた場所
    private float sparkTimer = 0f;

    private void Start()
    {
        reached = new bool[guidePoints.Length];
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        Transform target = GetTarget();
        if (target == null)
        {
            return;
        }

        //目的地のすぐ近くにいるときは出さない
        if (Vector3.Distance(player.position, target.position) < arriveDistance)
        {
            return;
        }

        sparkTimer += Time.deltaTime;
        if (sparkTimer >= sparkInterval)
        {
            sparkTimer = 0f;
            SendSpark(target);
        }
    }

    //今案内する場所を返す
    private Transform GetTarget()
    {
        for (int i = 0; i < guidePoints.Length; i++)
        {
            if (IsDone(i))
            {
                continue;
            }

            //着いたら終わりにする場所なら、プレイヤーが着いたときに終わりにして次へ
            if (guidePoints[i].SetFlagWhenArrive && Vector3.Distance(player.position, guidePoints[i].Point.position) < arriveDistance)
            {
                reached[i] = true;
                if (FlagManager.Instance != null && guidePoints[i].DoneFlag != "")
                {
                    FlagManager.Instance.SetFlag(guidePoints[i].DoneFlag);
                }
                continue;
            }
            return guidePoints[i].Point;
        }
        return null;
    }

    //i 番目の場所が終わっているか
    private bool IsDone(int i)
    {
        if (reached[i])
        {
            return true;
        }
        if (FlagManager.Instance != null && guidePoints[i].DoneFlag != "")
        {
            return FlagManager.Instance.HasFlag(guidePoints[i].DoneFlag);
        }
        return false;
    }

    //プレイヤーの足もとから目的地へ光を走らせる
    private void SendSpark(Transform target)
    {
        GameObject spark = Instantiate(sparkPrefab, player.position + Vector3.down * sparkDrop, Quaternion.identity);
        NavMeshAgent sparkAgent = spark.GetComponent<NavMeshAgent>();
        if (sparkAgent.isOnNavMesh)
        {
            sparkAgent.destination = target.position;
            Destroy(spark, sparkLifeTime);
        }
        else
        {
            //近くに道が無いときは出さない
            Destroy(spark);
        }
    }
}
