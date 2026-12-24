using System.Collections.Generic;

namespace NeonHorizon
{
    /// <summary>Haritadan gelen gerçek zincir adlarını oyunun uydurma adlarına çevirir. Küçük esnaf, semt ve yapı adlarına dokunmaz.</summary>
    public static class NHMarka
    {
        private const string Liste = "MMM Migros=MMM Migrom|MM Migros=MM Migrom|Domino's Pizza=Domina Pizza|Albaraka Türk=Bereket Katılım|Fibaba Bank=Fibrabank|T-Bank=Boğaz Bank|A101=B202|Şok=Çat Market|ŞOK=Çat Market|BİM=İBM|Bim=İBM|CarrefourSA=Karfur 77|Carrefour=Karfur 77|Migros=Migrom|Macrocenter=Makro Nova|Mopaş=Mopa|Hakmar=Hakman|Happy Center=Mutlu Sepet|Grosper=Grospa|File=Fileli|Metro=Metra|" +
            "Akbank=Pakbank|Garanti=Teminat|Yapı Kredi=Yapı Kredisi 77|Yapı ve Kredi=Yapı Kredisi 77|Türkiye İş Bankası=Boğaz İş Bankası|İş Bankası=Boğaz İş Bankası|Ziraat=Harman|QNB=QNX Bank|Finansbank=QNX Bank|Halkbank=Mahallebank|Vakıfbank=Vakfebank|VakıfBank=Vakfebank|Vakıf Katılım=Vakfe Katılım|TEB=TEP Bank|Denizbank=Dalgabank|DenizBank=Dalgabank|Kuveyt Türk=Körfez Katılım|Türkiye Finans=Anadolu Finans 77|HSBC=HSBK|Şekerbank=Lokumbank|Anadolubank=Trakyabank|ING=INK Bank|Odeabank=Odabank|Odea=Odabank|Alternatif Bank=Öteki Bank|Fibabanka=Fibrabank|ICBC=IKBK|Burgan Bank=Burgu Bank|Albaraka=Bereket Katılım|Turkish Bank=Boğaz Bank|" +
            "Turkcell=Neocell|Vodafone=Vodanova|Türk Telekom=Neon Telekom|Starbucks=Starbaks 2077|Caffè Nero=Caffè Nora|Caffe Nero=Caffè Nora|Espressolab=Espresso Lab-9|Kahve Dünyası=Kahve Gezegeni|Tchibo=Çibo|Caribou Coffee=Karibu Kahve|Gloria Jean's=Gloria June|Kaffee Schütz=Kaffee Schatz|Mado=Madonya|MADO=Madonya|Simit Sarayı=Simit Kulesi|Midpoint=Orta Nokta|Happy Moon's=Happy Neon's|" +
            "McDonald's=MekDonat|McDonald’s=MekDonat|Burger King=Burger Sultan|Popeyes=Popiz|KFC=KFÇ|Subway=Sabvey|Domino's=Domina Pizza|Domino’s=Domina Pizza|Papa John's=Papa Can|Little Caesars=Küçük Kayser|Pizza Hut=Pizza Kulübesi|Komagene=Komagen 77|Tavuk Dünyası=Tavuk Galaksisi|Köfteci Yusuf=Köfteci Yavuz|Burger Yiyelim=Burger Diyelim|Pizzabulls=Pizza Boğa|Arby's=Arbi|Usta Dönerci=Usta Döner 77|" +
            "Arçelik=Arçel|Bosch=Boş Elektrik|Beko=Beka|Vestel=Vesta|Miele=Mila|Tefal=Tefa|Siemens=Simenz|Samsung=Samyang|Apple=Elma|Teknosa=Teknova|MediaMarkt=Medya Mart|Media Markt=Medya Mart|Petrol Ofisi=Petrol Odası|Opet=Öpet Enerji|Shell=Kabuk Enerji|TotalEnergies=Tota Enerji|Total=Tota Enerji|BP=BQ Enerji|Aytemiz=Aytemur|" +
            "Gratis=Bedava|Watsons=Vatson|Rossmann=Rosman|Eve=Evi|MAC Cosmetics=MAK Kozmetik|Yves Rocher=İv Roşe|Sephora=Sefora 77|Penti=Penta|Suwen=Suven|Calzedonia=Kalzedon|LC Waikiki=LC Vaykiki|Koton=Kotan|Damat Tween=Damat Tvin|DeFacto=De Fakto 77|H&M=N&M|Mango=Mangu|Zara=Zora|Mavi=Lacivert|Boyner=Boyna|Skechers=Skeçır|Nike=Naykı|Adidas=Adidaş|Fenerium=Kanarya Store|Koçtaş=Taştaş|IKEA=IKEYA|English Home=Moda Home|Madame Coco=Madam Koko|Enza Home=Enzo Ev|İstikbal=İstiklal Mobilya|Bellona=Bellina|Yataş=Yatsa|Doğtaş=Dağtaş|İDAŞ=İDEŞ|İşbir=İşbirlik|Çilek Odası=Kiraz Odası|VitrA=Vitro|Karaca=Ceylan|Tedi=Teda|D&R=D&K|Toyzz Shop=Oyunzz|" +
            "Yurtiçi Kargo=Şehiriçi Kargo|Aras Kargo=Çoruh Kargo|MNG Kargo=MNK Kargo|Sürat Kargo=Hızır Kargo|PTT=PTX|Zipcar=Zapcar|Mercedes-Benz=Merkür Oto|Mercedes=Merkür Oto|Renault=Reno 77|Toyota=Toyata|Honda=Hanedan Oto|Hyundai=Hanyıl|Volkswagen=Volksvan|Ford=Fort Oto|Fiat=Fiyat Oto|BMW=BMV Oto|Audi=Odi|Michelin=Mişelin|Paribu Cineverse=Yıldız Sinemaları|Cinemaximum=Yıldız Sinemaları";
        private static Dictionary<string, string> tam;
        public static string Ad(string s)
        {
            if (string.IsNullOrEmpty(s)) return s; if (tam == null) { Dictionary<string, string> d = new Dictionary<string, string>(); foreach (string q in Liste.Split('|')) { int i = q.IndexOf('='); d[q.Substring(0, i)] = q.Substring(i + 1); } tam = d; }
            if (tam.TryGetValue(s, out string y)) return y;
            // "Garanti Bankası", "Migros Jet": başındaki zincir adı değişir, kalanı durur (en uzun eşleşme)
            for (int i = s.LastIndexOf(' '); i > 0; i = s.LastIndexOf(' ', i - 1)) if (tam.TryGetValue(s.Substring(0, i), out y) && Uygun(s.Substring(0, i), s.Substring(i + 1))) return y + s.Substring(i); return s;
        }
        // Gündelik kelime olan adlar yalnız zincirin bilinen ekleriyle çevrilir ("Karaca Eczanesi", "Mavi Kafe" esnaftır).
        private static bool Uygun(string on, string ek) { switch (on) { case "Mavi": case "Eve": case "Karaca": case "Metro": case "File": case "Total": case "Apple": case "Mango": case "Honda": case "Gratis": case "Şok": case "Mado": return ek == "Jeans" || ek == "Home" || ek == "Market" || ek == "Store" || ek == "Shop" || ek == "Kozmetik"; default: return true; } }
        public static void Hepsi(string[] a) { for (int i = 0; i < a.Length; i++) a[i] = Ad(a[i]); }
    }
}
