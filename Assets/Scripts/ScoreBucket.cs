using UnityEngine;

public class ScoreBucket : MonoBehaviour
{
    [Header("Sepet Puan Deðeri")]
    [Tooltip("Bu sepete bilye düþtüðünde eklenecek puan miktarý")]
    public int bucketValue = 10;

    private void OnTriggerEnter(Collider other)
    {
        // Çarpan objenin bilye olup olmadýðýný etiketine (Tag) bakarak kontrol ediyoruz
        if (other.CompareTag("Ball"))
        {
            // GameManager'a puaný ekle komutu gönderiyoruz
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(bucketValue);
                Debug.Log(bucketValue + " Puan kazanýldý! Yeni toplam puan: " + GameManager.Instance.puan);
            }

            // Bilyeyi sahneden siliyoruz (sepetin içinde kaybolmuþ oluyor)
            Destroy(other.gameObject);
        }
    }
}