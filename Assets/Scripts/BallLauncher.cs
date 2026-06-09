using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("Bilye Ayarlarý")]
    public GameObject ballPrefab;       // Assets klasöründeki Bilye Prefabýnýz
    public Transform spawnPoint;        // Bilyenin doðacaðý boþ obje (SpawnPoint)

    [Header("Fýrlatma Kuvveti (Rastgelelik)")]
    [Tooltip("Bilyenin fýrlatýlacaðý minimum yukarý yönlü kuvvet")]
    public float minLaunchForce = 12f;  // Topun çok yükselmesini engellemek için buradan gücü azaltabilirsiniz

    [Tooltip("Bilyenin fýrlatýlacaðý maksimum yukarý yönlü kuvvet")]
    public float maxLaunchForce = 18f;  // Gücün bazen hýzlý bazen yavaþ olmasý için maksimum sýnýr

    /// <summary>
    /// GameManager'dan çaðrýlan top fýrlatma fonksiyonu
    /// </summary>
    public void LaunchBall()
    {
        if (ballPrefab == null || spawnPoint == null)
        {
            Debug.LogError("HATA: Ball Prefab veya Spawn Point, BallLauncher scriptine atanmamýþ!");
            return;
        }

        // Bilyeyi belirlenen Spawn noktasýnda oluþturuyoruz
        GameObject ball = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);

        // Fizik motoru için Rigidbody bileþenini alýyoruz
        Rigidbody rb = ball.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // Senin istediðin "bazen yavaþ bazen hýzlý" mekaniði için iki kuvvet arasýnda rastgele bir deðer seçiyoruz
            float randomForce = Random.Range(minLaunchForce, maxLaunchForce);

            // Bilyeye yukarý doðru anlýk (Impulse) darbe uygulayarak fýrlatýyoruz
            rb.AddForce(Vector3.up * randomForce, ForceMode.Impulse);
        }
        else
        {
            Debug.LogError("HATA: Fýrlatýlmak istenen bilye objesinde 'Rigidbody' bileþeni bulunamadý!");
        }
    }
}