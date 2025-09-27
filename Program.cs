/*
 
                                                            Rules

Network Programming - Şəbəkə programlaşdırması - Biz Şəbəkə proggramlaşdırma zamanı şəbəkədə proqramların bir-birilə necə əlaqə saxlamasını öyrənirik.
İlk növbədə programmlaşdırmada şəbəkə iki və daha artıq cihazın bir-birilə məlumat mübadiləsi aparması deməkdir. Bu cihazlar kompüterlər, serverlər, routerlər və s. ola bilər.
Kompyuter - giriş və çıxış qurğuları olan informasiya emal edən elektron cihazdır.
Şəbəkədə istifadə etdiyimiz cihazlarında bəzi növləri var məsələn Host Devices və ya EndPoint Devices:
Host Devices
Yəni bu cihazlar şəbəkə əlaqələrinin son nöqtəsi kimi çıxış edirlər.
Host devicelara Desktop Computer, Laptop, Server, Tablet, Smartphone, Printer, Camera, IP Telefonlar, Scanner və s. aiddir.


Intermediary devices - Orta cihazlar - Yəni bu cihazlar məlumatların bir hostdan digər hosta ötürülməsində vasitəçi rolunu oynayırlar.
Bu cihazlara Router, Switch, Access Point, Wireless Router, Modem və s. aiddir. İndi gəlin bu cihazların nə iş gördüyünə nəzər yetirək
Modem - Modem (modulator-demodulator) - bu cihaz internet provayderindən gələn siqnalı kompüterin başa düşəcəyi formata çevirir və əksinə.
Router - Router (marşrutlaşdırıcı) - bu cihaz şəbəkələr arasında məlumat paketlərini yönləndirir. Məsələn, evinizdəki router internet provayderindən gələn siqnalı evinizdəki bütün cihazlara paylayır.
Wireless Router - Wireless Router (simli-siməsiz marşrutlaşdırıcı) - bu cihaz həm simli, həm də siməsiz şəbəkə bağlantılarını idarə edir. Məsələn, evinizdəki wireless router həm kompüterləri, həm də telefonları internetə qoşur.
Switch - Switch (açar) - bu cihaz şəbəkə daxilində məlumat paketlərini hostlara yönləndirir. Məsələn, ofisdəki switch bütün kompüterləri bir-birilə əlaqələndirir.
Acces point - Access Point(giriş nöqtəsi) - Bu cihaz simsiz şəbəkə siqnallarının daha uzaq məsafəyə çatmasını təmin edir. Məsələn, böyük ofislərdə access pointlər vasitəsilə bütün sahədə Wi-Fi əhatə dairəsi yaradılır.

Network Topology - Şəbəkə topologiyası - Yəni şəbəkədəki cihazların bir-birilə necə əlaqə saxlamasını göstərən sxemdir.
Network Programmingdə bir neçə npv Topologiya var və gəlin bunları nəzərdən keçirək:

1. PAN - (Personal Area Network) - Şəxsi sahə şəbəkəsi - Bu topologiya adətən bir insanın şəxsi cihazlarını 
(məsələn, telefon, planşet, laptop) bir-birilə əlaqələndirmək üçün istifadə olunur. Məsələn, Bluetooth vasitəsilə telefon və qulaqlıq arasında əlaqə yaratmaq.

2. LAN - (Local Area Network) - Lokal sahə şəbəkəsi - Bu topologiya sadəcə cabellər vasitəsilə adətən kiçik ərazilərdə, məsələn, evdə, ofisdə və ya məktəbdə istifadə olunur. 
Məsələn, evdəki bütün kompüterləri və telefonları bir-birilə əlaqələndirmək üçün Wi-Fi router istifadə etmək. 

3. WLAN - (Wireless Local Area Network) - Simsiz lokal sahə şəbəkəsi - Bu topologiya simsiz texnologiyalar vasitəsilə adətən kiçik ərazilərdə istifadə olunur.

4. VLAN - (Virtual Local Area Network) - Virtual lokal sahə şəbəkəsi - Bu topologiya fiziki olaraq eyni şəbəkədə olan cihazları virtual olaraq fərqli şəbəkələrə bölmək üçün istifadə olunur.
 
5. WMN - (Wireless Mesh Network) - Simsiz mesh şəbəkəsi - Bu topologiya hər bir cihazın digər cihazlarla birbaşa əlaqə saxladığı və məlumatları bir-birilə ötürdüyü şəbəkə növüdür. 
Məsələn, bizim bir neçə otağımız var və bunlarda fərqli access pointlər yerləşibki bunlarda bir-birilə əlaqə saxlayır və biz bütün otaqlarda internetə qoşula bilirik.

6. MAN - (Metropolitan Area Network) - Metropoliten sahə şəbəkəsi - Bu topologiya şəhər və ya böyük ərazilərdə istifadə olunur və adətən bir neçə LAN-ı birləşdirir.
 
7. WAN - (Wide Area Network) - Geniş sahə şəbəkəsi - Bu topologiya ölkələr və ya qitələr arasında istifadə olunur və adətən bir neçə MAN-ı birləşdirir. Məsələn, internet ən böyük WAN nümunəsidir.
 
8. VPN - (Virtual Private Network) - Virtual özəl şəbəkə - Bu topologiya internet üzərindən təhlükəsiz və şifrələnmiş əlaqə yaratmaq üçün istifadə olunur. Bu zaman bir şifrələnmiş virtual bir tunel yaradılır ki,
bu tunel vasitəsilə məlumatlar ötürülür. Burada həm də Getaway anlayışı var ki, bu da şəbəkələr arasında əlaqə yaradan cihazdır. Məsələn, iş yerindəki kompüterdən evdəki serverə təhlükəsiz şəkildə qoşulmaq üçün VPN istifadə etmək.
 
Proxy Server - Bu zaman bir müavin server istifadə olunur ki, bu server vasitəsilə istifadəçi internetə qoşulur. Proxy server istifadəçinin IP ünvanını gizlədir və təhlükəsizliyi artırır.



                                                                                Models
Model - Bir neçə model varki buda şəbəkələrin necə işlədiyini göstərir.

OSI Model (Open Systems Interconnection Model) - Açıq sistemlərin qarşılıqlı əlaqəsi modeli - Bu model şəbəkə əlaqələrini yeddi təbəqəyə bölür:
1. Physical Layer (Fiziki təbəqə) - Bu təbəqə fiziki bağlantıları və siqnal ötürülməsini idarə edir. Məsələn, kabellər, switchlər və digər fiziki cihazlar bu təbəqəyə aiddir.

2. Data Link Layer (Məlumat əlaqə təbəqəsi) - Bu təbəqə məlumatların fiziki təbəqədən ötürülməsini və səhvlərin aşkarlanmasını təmin edir. Məsələn, MAC ünvanları və switchlər bu təbəqəyə aiddir.
Bu mexanizm NIC(Network Interface Card) vasitəsilə həyata keçirilir. 
NIC - Şəbəkə İnterfeys Kartı - Bu kart kompüterin şəbəkəyə qoşulmasını təmin edən aparatdır. Hər bir NIC-in unikal MAC ünvanı var ki, bu da şəbəkədə cihazların identifikasiyası üçün istifadə olunur.
Bu MAC ünvanlarının 2 hissəsi var. Birinci hissə istehsalçını göstərir və 24 bitdir. İkinci hissə isə cihazın unikal identifikatorudur və 24 bitdir.

3. Network Layer (Şəbəkə təbəqəsi) - Bu təbəqə məlumat paketlərinin marşrutlaşdırılmasını və ünvanlanmasını idarə edir. Məsələn, IP ünvanları və routerlər bu təbəqəyə aiddir.
IP(Internet Protokol) ünvan bir protokoldur ki buda bir qaydalar toplusudur ki biz bunun vasitəsilə internetdə məlumatların necə ötürülməsini müəyyən edirik.
Hər bir device-ın öz standart IP ünvanı var və buda 127.0.0.1 kimi görünür.

4. Transport Layer (Nəqliyyat təbəqəsi) - Bu təbəqə məlumatların etibarlı ötürülməsini və axın nəzarətini təmin edir. Məsələn, TCP və UDP protokolları bu təbəqəyə aiddir.
TCP(Transmission Control Protocol) - Bu protokol məlumatların etibarlı və ardıcıl şəkildə ötürülməsini təmin edir. Məsələn, veb səhifələrin yüklənməsi zamanı TCP istifadə olunur.
UDP(User Datagram Protocol) - Bu protokol məlumatların sürətli şəkildə ötürülməsini təmin edir, lakin etibarlılığı təmin etmir. Məsələn, video yayımı və onlayn oyunlar zamanı UDP istifadə olunur.

5. Session Layer (Sessiya təbəqəsi) - Bu təbəqə əlaqələrin yaradılmasını, idarə olunmasını və sonlandırılmasını təmin edir. Məsələn, sessiya idarəetmə protokolları bu təbəqəyə aiddir.

6. Presentation Layer (Təqdimat təbəqəsi) - Bu təbəqə məlumatların formatlanmasını, şifrələnməsini və sıxılmasını təmin edir. Məsələn, SSL/TLS protokolları bu təbəqəyə aiddir.

7. Application Layer (Tətbiq təbəqəsi) - Bu təbəqə istifadəçi proqramları və şəbəkə xidmətləri ilə əlaqə yaradır. Məsələn, HTTP, FTP, SMTP protokolları bu təbəqəyə aiddir.
 

TCP/IP Model (Transmission Control Protocol/Internet Protocol Model) - Bu model dörd təbəqəyə bölünür:
1. Network Interface Layer (Şəbəkə interfeysi təbəqəsi) - Bu təbəqə fiziki bağlantıları və siqnal ötürülməsini idarə edir. Məsələn, kabellər, switchlər və digər fiziki cihazlar bu təbəqəyə aiddir.

2. Internet Layer (İnternet təbəqəsi) - Bu təbəqə məlumat paketlərinin marşrutlaşdırılmasını və ünvanlanmasını idarə edir. Məsələn, IP ünvanları və routerlər bu təbəqəyə aiddir.

3. Transport Layer (Nəqliyyat təbəqəsi) - Bu təbəqə məlumatların etibarlı ötürülməsini və axın nəzarətini təmin edir. Məsələn, TCP və UDP protokolları bu təbəqəyə aiddir.

4. Application Layer (Tətbiq təbəqəsi) - Bu təbəqə istifadəçi proqramları və şəbəkə xidmətləri ilə əlaqə yaradır. Məsələn, HTTP, FTP, SMTP protokolları bu təbəqəyə aiddir.
 
 
 
                                                                                      IP

IP - (Internet Protocol) - Şəbəkədə hər cihazın ünvanını göstərən protokoldur. Bu ünvanlar həmişə unikal olur. 
Sadə dildə desək əgər biz bir insanın ev ünvanını tapmaq üçün küçə bina və mənzili bilərək tam dəqiq tapa biliriksə IP ilədə cihazın şəbəkədəki dəqiq ünvanını tapmaq mümkündür.

IP-nin əsas vəzifələri:
1. Adressing - Hər cihazın Şəbəkədə tutduğu yeri tapmaq.
2. Routing - Məlumat paketlərini düzgün ünvanlara göndərmək.
3. Identification - hər cihazın kimliyini təyin etmək.

        IPv4
IPv4 - (Internet Protocol version 4) - Ən çox istifadə olunan IP ünvanıdır.
32 bit uzunluqludur -> Təxminən 4.3 mlrd unikal ünvar.(2³²)
Yazılış forması - 4 ədəd(0-255) nöqtə ilə bu ədədlər ayrılır.(127.0.0.1)
Çatışmazlığı isə odur ki artıq internetdə cihazlar artır və IP ünvanlar çatışmır.

    

        IPv6
IPv6 - (Internet Protocol version 6) - IPv4-ün varisidir.
128 bit uzunluqludur -> təxminən 3.4*10³⁸ unikal ünvan. Demək olar ki sonsuz sayda.
yazılış forması: 8 blok, hexadecimal sistemdə.(2001:0db8:85a2:0001:0001:8a2e:0371:7121)
Təkmilləşdirilmiş xüsusiyyətlər:
Daha sürətli marşrutlama.
Təhlükəsizlik üçün IPsec daxildən dəstəklənir.
Mobil cihazlara daha uyğun (məsələn, telefon şəbəkələri artıq IPv6-ya keçir).
Bu versiya yeni standartdır və getdikcə istifadəsi daha da artır

 
 
 
 
 
 
 
 
 
 
 
 
 
 */