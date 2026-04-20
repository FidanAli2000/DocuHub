namespace GovBridge.Domain.Enums;

public enum ServiceType
{
    // 🛡️ Hərbi Xidmət və Müdafiə
    MilitaryStatus = 1,          // Hərbi Çağırış Statusu
    MobilizationInfo = 2,        // Səfərbərlik və QR Təhkimat
    OfficerTraining = 3,         // Ehtiyatda olan Zabitlərin Təkmilləşməsi

    // 🌍 Konsulluq və Miqrasiya
    ConsularRegistration = 10,   // E-Registration (Xaricdəki vətəndaşlar)
    PassportRenewal = 11,        // E-Pasport Yenilənməsi
    ApostilleService = 12,       // Apostil və Legallaşdırma

    // 🎓 Təhsil və İnnovasiya
    BlockchainDiploma = 20,      // Diplomların Blockchain Təsdiqi
    AbroadEducationPortal = 21,  // Xaricdə Təhsil (Dövlət Proqramı)

    // 💰 Maliyyə və Vergi
    TaxAndCustoms = 30,          // Vergi və Gömrük Bəyanatları
    SocialPayments = 31          // Sosial Ödənişlər (ASAN Pay İnteqrasiyası)
}