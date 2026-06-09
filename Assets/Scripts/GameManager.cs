using UnityEngine;
using TMPro; // UI elemanlarý için TextMeshPro kullanýyoruz

public class GameManager : MonoBehaviour
{
    // ScoreBucket veya diðer scriptlerin GameManager.Instance þeklinde eriþebilmesi için Singleton (Tekil Örnek) yapýsý
    public static GameManager Instance { get; private set; }

    [Header("Arayüz (UI) Elemanlarý")]
    public TextMeshProUGUI puanText;       // Ekranda "Puan: 100" yazacak metin bileþeni
    public TextMeshProUGUI atisText;       // Ekranda "Atýþ Hakký: 5" yazacak metin bileþeni
    public GameObject purchasePanel;       // Onay penceresi (Evet/Hayýr butonlarý olan panel)

    [Header("Oyun Elemanlarý")]
    public BallLauncher launcher;          // Bilyeyi fýrlatan fýrlatýcý scripti

    [Header("Oyun Deðerleri")]
    public int puan = 100;                 // Baþlangýç puaný 100
    public int atisHakki = 5;              // Baþlangýç atýþ hakký 5

    private void Awake()
    {
        // Singleton baðlantýsýný gerçekleþtiriyoruz
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Eðer BallLauncher elle sürüklenmediyse sahneden otomatik bulur
        if (launcher == null)
        {
            launcher = FindObjectOfType<BallLauncher>();
        }

        // Oyun baþlarken onay panelini kapalý yapýyoruz
        if (purchasePanel != null)
        {
            purchasePanel.SetActive(false);
        }

        // Skor tablosunu güncelliyoruz
        UpdateUI();
    }

    /// <summary>
    /// Kýrmýzý "BAS" butonuna týklandýðýnda çalýþacak olan ana fýrlatma fonksiyonu
    /// </summary>
    public void OnBasButtonClicked()
    {
        if (atisHakki > 0)
        {
            atisHakki--;
            UpdateUI();

            if (launcher != null)
            {
                launcher.LaunchBall(); // Top fýrlatýlýyor!
            }
            else
            {
                Debug.LogError("BallLauncher scripti bulunamadý! Lütfen sahnedeki fýrlatýcýyý GameManager'a baðlayýn.");
            }
        }
        else
        {
            // Atýþ hakký kalmadýysa ve puaný en az 10 ise onay panelini açarýz
            if (puan >= 10)
            {
                if (purchasePanel != null)
                {
                    purchasePanel.SetActive(true);
                }
            }
            else
            {
                Debug.Log("Puanýnýz 10'dan az olduðu için yeni atýþ hakký alamazsýnýz!");
            }
        }
    }

    /// <summary>
    /// Onay panelindeki "EVET" butonuna basýldýðýnda çalýþacak fonksiyon
    /// </summary>
    public void OnEvetButtonClicked()
    {
        if (puan >= 10)
        {
            puan -= 10;          // 10 puan düþüyoruz
            atisHakki += 1;      // Sadece 1 yeni atýþ hakký ekliyoruz (+1 hak gelir)
            UpdateUI();          // Ekrandaki yazýlarý güncelliyoruz

            if (purchasePanel != null)
            {
                purchasePanel.SetActive(false); // Satýn alma panelini kapatýyoruz ve gizliyoruz
            }

            // DÝKKAT: Burada otomatik fýrlatma (OnBasButtonClicked) yapmýyoruz.
            // Oyuncu atýþ hakkýný aldýktan sonra kendisi tekrar kýrmýzý "BAS" butonuna basmalýdýr.
        }
    }

    /// <summary>
    /// Onay panelindeki "HAYIR" butonuna basýldýðýnda çalýþacak fonksiyon
    /// </summary>
    public void OnHayirButtonClicked()
    {
        if (purchasePanel != null)
        {
            purchasePanel.SetActive(false); // Paneli hiçbir iþlem yapmadan kapatýr
        }
    }

    /// <summary>
    /// Bilye sepetlere girdiðinde puan eklemek için çaðrýlan fonksiyon
    /// </summary>
    public void AddScore(int miktar)
    {
        puan += miktar;
        UpdateUI();
    }

    /// <summary>
    /// Eski kod yapýlarýyla uyumluluk için alternatif puan ekleme fonksiyonu
    /// </summary>
    public void PuanEkle(int miktar)
    {
        AddScore(miktar);
    }

    /// <summary>
    /// Arayüzdeki metinleri güncelleyen fonksiyon
    /// </summary>
    private void UpdateUI()
    {
        if (puanText != null)
        {
            puanText.text = "Puan: " + puan;
        }

        if (atisText != null)
        {
            atisText.text = "Atýþ Hakký: " + atisHakki;
        }
    }
}