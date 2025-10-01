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

 
 
 
                                                                                        Network Protocols
Şəbəkə protokolu — şəbəkədə cihazların və proqramların bir-biri ilə ünsiyyət qaydalarını müəyyən edən standartdır.
Sadə dillə: kompüterlər bir-birini başa düşsün deyə ortaq “dil”.

FTP - (File Transfer Protocol) - Fayl ötürmə protokolu - Bu protokol şəbəkə üzərindən faylların ötürülməsini təmin edir. Məsələn, veb serverlərdən faylların yüklənməsi üçün istifadə olunur. Şifrəsiz işlədiyi üçün təhlükəsizlik baxımından zəifdir.
TFTP - (Trivial File Transfer Protocol) - Bu FTP-nin daha sadə versiyasıdır və əsasən kiçik faylların ötürülməsi üçün istifadə olunur. Məsələn, şəbəkə cihazlarının konfiqurasiya fayllarını yükləmək üçün istifadə olunur.
SMTP - (Simple Mail Transfer Protocol) - Sadə poçt ötürmə protokolu - Bu protokol elektron poçtun göndərilməsini təmin edir. Məsələn, e-poçt serverləri arasında mesajların ötürülməsi üçün istifadə olunur. Sadəcə göndərməni təmin edir, qəbul etməyi və oxumanı təmin etmir.
POP3 - (Post Office Protocol Version 3) - Serverdəki e-poçtları endirmək üçün istifadə olunur. Məhdudiyyət: mail endiriləndən sonra çox vaxt serverdən silinir. Hostumuzda az yer olan dövrlərdə istifadə olunur. İndi POP3 çox istifadə olunmur.
IMAP - (Internet Message Access Protocol) - Serverdəki e-poçtları idarə etmək və oxumaq üçün nəzərdə tutulub. POP3-dən fərqli olaraq mail serverdə qalır və cihazlar arasında sinxron olur. Ən çox istifadə olunan mail protokoludur.
HTTP - (HyperText Transfer Protocol) - Web səhifələrin brauzer və server arasında ötürülməsi üçün əsas protokoldur.
HTTPS - (HTTP Secure) - HTTP-nin şifrələnmiş versiyasıdır. Məlumatların təhlükəsiz ötürülməsini təmin edir.
RDP - (Remote Desktop Protocol) - Microsoftun uzaqdan masaüstünə qoşulma protokoludur.
SSH - (Secure Shell) - Bu protokol uzaq serverlərə təhlükəsiz şəkildə qoşulmaq üçün istifadə olunur. Məsələn, server idarəetməsi və fayl ötürülməsi üçün istifadə olunur.
Telnet - Bu protokol uzaq serverlərə qoşulmaq üçün istifadə olunur, lakin məlumatları şifrələmədiyi üçün təhlükəsizlik baxımından zəifdir. Məsələn, köhnə sistemlərdə uzaq idarəetmə üçün istifadə olunur.
DNS - (Domain Name System) - Bu protokol domen adlarını IP ünvanlarına çevirir. Məsələn, www.example.com domen adı kompüterin başa düşəcəyi IP ünvanına çevrilir.
LDAP - (Lightweight Directory Access Protocol) - Bu protokol şəbəkədəki resursların (məsələn, istifadəçilər, qruplar) idarə olunmasını təmin edir. Məsələn, şirkət daxilində istifadəçi məlumatlarının saxlanması və idarə olunması üçün istifadə olunur.
DHCP - (Dynamic Host Configuration Protocol) - Bu protokol şəbəkəmizdə durmadan IP ünvanı paylayır. UDP üzərində işləyir çünki bu paylanan hər IP addressi üçün yoxlama etsə biz artıq iş görə bilmərik.

                                                                                        Ports

Port - Şəbəkədə programların ünsiyyət üçün istifadə etdiyi qapıdır. Computer-in IP ünvanı onun ev ünvanı kimidir. Port isə bu ev daxilində olan otaqlar kimidir və hansı xidmətin işlədiyini bildirir.
Bu portlarında hər birinin öz kodu varki bununlada biz şəbəkədə hansı portun istifadə olunmasını təyin edirik.
Məsələn:
192.168.1.10:80 → həmin kompüterdə HTTP xidməti
192.168.1.10:3389 → həmin kompüterdə RDP xidməti

Portlar 3 əsas növə bölünür:
1. Well known ports (0 - 1023) - Standart protokollar üçün ayrılmış portlardır.
2. Registered ports (1024 - 49151) - müəyyən programlar və tətbiqlər üçün istifadə olunur.
3. Dynamic/Ephemeral ports (49152 - 65535) - müvəqqəti bağlantılar üçün istifadə olunur.

İndi gəlin əsas protokolların istifadə etdiyi portlara nəzər yetirək.

FTP - 20(data), 21(control) - TCP
TFTP - 69 - UDP
SMTP - 25(köhnə),587(təhlükəsiz göndəriş), 465(SSL) - TCP
POP3 - 110(normal), 995(SSL/TLS) - TCP
IMAP - 143(normal), 993(SSL/TLS) - TCP
HTTP - 80 - TCP
HTTPS - 443 - TCP/UDP
RDP - 3389 - TCP/UDP
SSH - 22 - TCP
Telnet - 23 - TCP
DNS - 53 - TCP/UDP
LDAP - 389 - TCP/UDP
DHCP - 67, 68 - UDP


*SSL - Secure Sockets Layer - Məlumatı şifrələyərək təhlükəsiz ötürmə mexanizmi.
*TLS - Transport Layer Security - SSL-in daha təkmilləşdirilmiş versiyasıdır ki burada şifrələmə alqoritmləri və təhlükəsizlik düzəlişləri var

Sadə nümunə
Tutaq ki, sən bank saytına daxil olursan:
HTTP olsaydı: login və şifrə açıq mətndə ötürüləcəkdi → haker Wi-Fi üzərindən oxuya bilərdi.
HTTPS (TLS ilə) → məlumat şifrələnir, yalnız server açar vasitəsilə oxuya bilir.

 
 
                                                                            Protocols for Send and Receive information
TCP - Transmission Control Protocol - Bu protokol məlumatların etibarlı və ardıcıl şəkildə ötürülməsini təmin edir. Məsələn, veb səhifələrin yüklənməsi zamanı TCP istifadə olunur.
UDP - User Datagram Protocol - Bu protokol məlumatların sürətli şəkildə ötürülməsini təmin edir, lakin etibarlılığı təmin etmir. Məsələn, video yayımı və onlayn oyunlar zamanı UDP istifadə olunur.
 
 



                                                                                        Network in Code example
 

İndi gəlin baxaq görək code hissəsində bu işimiz necə olur və Protocollar necə işləyir.
Bu hissədə yazılan code nümunəsində Socket classından istifadə edirik ki buda Network proqramlaşdırmada əsas classdır. 
Digər classlardan istifadə zamanıda arxa planda Socket classı istifadə olunur.

TCP Client-Server nümunəsi:
*/

using System.Net;
using System.Net.Sockets;
using System.Text;
#region TCP code 
//#region Listener
//var ipAddress = IPAddress.Loopback; // Burada localhost
//var port = 8080;

//// Socket şəbəkə proqramlaşdırmada ən sadə və əsas vasitədir. Socket IP ünvanı və portu ilə birləşməni təmin edir. Socket iki əsas növə bölünür: Client və Server Socket-ləri.
//Socket listener = new Socket(
//    AddressFamily.InterNetwork, // IPv4
//    SocketType.Stream, // Stream socket (TCP)
//    ProtocolType.Tcp); // TCP protokolu
//// Bu Socketimiz server socketdir. Yəni bu socket server rolunu oynayır və gələn bağlantıları qəbul edir.

//var endPoint = new IPEndPoint(ipAddress, port);
//listener.Bind(endPoint); // Socketi IP ünvanı və port ilə bağlayırıq.
//var backLog = 1; // Gözləmə növbəsinin uzunluğu
//listener.Listen(backLog); // Socketi dinləməyə başlayırıq.
//// backlog — Listen(backlog) funksiyasına verdiyiniz rəqəmdir və “serverin gözləmə (pending) növbəsində eyni anda neçə gələn (hələ Accept() ilə götürülməmiş) 
//// bağlantının saxlanıla biləcəyini” müəyyən edir.
//var length = 0;
//var buffer = new byte[1024]; // Məlumat üçün yaddaş sahəsi
//var message = string.Empty;
//Socket client = null; // Client socket üçün dəyişən

//while (true)
//{
//    Console.WriteLine($"Listener listen at: {listener.LocalEndPoint}");
//    await Task.Run(() =>
//    {
//        client = listener.Accept(); // Gələn bağlantını qəbul edir
//        do
//        {
//            length = client.Receive(buffer); // Məlumatı qəbul edir 
//            // Receive methodu massivi götürür və bu massivə gələn məlumatı yükləyir daha sonra isə length dəyişəninə gələn məlumatın uzunluğunu qaytarır.
//            message = Encoding.Default.GetString(buffer, 0, length); // Məlumatı stringə çevirir
//            if (message.ToLower() == "exit")
//            {
//                client.Shutdown(SocketShutdown.Both); // Bağlantını bağlayır
//                client.Dispose(); // Resursları azad edir
//                break;
//            }
//        } while (true);
//    });
//}
//// Bu code blokunda Listener socketi gələn bağlantıları qəbul edir və hər bağlantı üçün yeni bir client socket yaradır.
//#endregion
//#region Client
//Socket sender = new Socket(
//    AddressFamily.InterNetwork, // IPv4
//    SocketType.Stream, // Stream socket (TCP)
//    ProtocolType.Tcp); // TCP protokolu

//var serverEndPoint = new IPEndPoint(ipAddress, port);
//var senderMessage = string.Empty;

//try
//{
//    sender.Connect(serverEndPoint); // Serverə qoşulur
//    if (sender.Connected)
//    {
//        Console.WriteLine("Sender connected");
//        while (true)
//        {
//            senderMessage = Console.ReadLine();
//            var data = Encoding.Default.GetBytes(senderMessage!); // Məlumatı byte massivinə çevirir
//            sender.Send(data); // Məlumatı göndərir
//        }
//    }
//    else Console.WriteLine("Sender not connected");

//}
//catch (Exception)
//{
//    Console.WriteLine("Sender not connected");
//}


//#endregion
#endregion


/*
UDP Client-Server nümunəsi:

*/

#region UDP code
//#region Server

//IPAddress.TryParse("127.0.0.1", out var ipAddressUDP);
//Socket udpServer = new Socket(
//    AddressFamily.InterNetwork, // IPv4
//    SocketType.Dgram, // Datagram socket (UDP)
//    ProtocolType.Udp); // UDP protokolu

//EndPoint connectionEndPoint = new IPEndPoint(ipAddressUDP!, 27001);
//udpServer.Bind(connectionEndPoint); // Socketi IP ünvanı və port ilə bağlayırıq.
//var bufferUDP = new byte[ushort.MaxValue]; // Məlumat üçün yaddaş sahəsi

//while (true)
//{
//    var length = udpServer.ReceiveFrom(bufferUDP, ref connectionEndPoint); // Məlumatı qəbul edir
//    var message = Encoding.Default.GetString(bufferUDP, 0, length); // Məlumatı stringə çevirir
//    Console.Write(message);
//}
//#endregion
//#region Client
//Socket clentUDP = new Socket(
//    AddressFamily.InterNetwork, // IPv4
//    SocketType.Dgram, // Datagram socket (UDP)
//    ProtocolType.Udp); // UDP protokolu

//var connectionEndPointClient = new IPEndPoint(ipAddressUDP!, 27001);
//var messageUDP = "Madrid";
//int count = 0;

//while (true)
//{
//    var bytes = Encoding.Default
//        .GetBytes(messageUDP[count++ % messageUDP.Length].ToString()); // Məlumatı byte massivinə çevirir bu hissə sonsuz sayda hərf göndərir
//    Thread.Sleep(100);
//    clentUDP.SendTo(bytes, connectionEndPointClient); // Məlumatı göndərir
//}

//#endregion

#endregion



/*


                                                                                    TcpClient and TcpListener example

TcpClient və TcpListener classları Socket classının daha yüksək səviyyəli abstraksiyasıdır. Bu classlar TCP protokolunu istifadə edərək şəbəkə proqramlaşdırmanı asanlaşdırır.
əlavə olaraq bu classlarda hazır metodlar var ki, bu metodlar vasitəsilə biz şəbəkə proqramlaşdırmanı daha asan şəkildə həyata keçirə bilirik.

*/

#region TcpClient & TcpListener
//#region TcpClient
//// TCP Client obyektini yaradırıq
//var client = new TcpClient();

//// Serverə qoşuluruq (localhost:27001)
//client.Connect(IPAddress.Loopback, 27001);

//// Server ilə məlumat göndərmək və almaq üçün NetworkStream götürürük
//var stream = client.GetStream();

//// Yazmaq üçün BinaryWriter (mesajı serverə göndərmək üçün)
//var bw = new BinaryWriter(stream);

//// Oxumaq üçün BinaryReader (serverdən cavab almaq üçün)
//var br = new BinaryReader(stream);

//// Göndəriləcək mesaj dəyişəni
//var message = string.Empty;

//// Serverdən gələn cavab dəyişəni
//var answer = string.Empty;

//// Sonsuz dövr – hər dəfə istifadəçidən mesaj alıb serverə göndərəcək
//while (true)
//{
//    // İstifadəçidən konsoldan mesajı oxuyuruq
//    message = Console.ReadLine();

//    // Mesajı serverə göndəririk
//    bw.Write(message!);

//    // Serverdən cavabı oxuyuruq
//    answer = br.ReadString();

//    // Cavabı ekrana yazdırırıq
//    Console.WriteLine(answer);
//    break;// sonrakı hissəyə keçmək üçün break əlavə etdim
//}
//#endregion

//#region TcpListener


//// TCP server yaradırıq (localhost:27001 portunda qulaq asır)
//var listener = new TcpListener(IPAddress.Loopback, 27001);

//// Serveri işə salırıq
//listener.Start();
//Console.WriteLine("Server started...");

//// Sonsuz dövr: müştəri gözləyir
//while (true)
//{
//    // Yeni müştəri bağlantısını qəbul edirik
//    var client1 = listener.AcceptTcpClient();
//    Console.WriteLine("Client connected!");

//    // Müştəri ilə əlaqə üçün stream alırıq
//    var stream1 = client1.GetStream();

//    // Yazmaq üçün BinaryWriter yaradırıq
//    var bw1 = new BinaryWriter(stream1);

//    // Oxumaq üçün BinaryReader yaradırıq
//    var br1 = new BinaryReader(stream1);

//    // Bu müştəri ilə işləyən sonsuz dövr
//    while (true)
//    {
//        // Müştərinin göndərdiyi mesajı oxuyuruq
//        var data = br1.ReadString();
//        Console.WriteLine($"From Client: {data}");

//        // Müştəriyə cavab göndəririk
//        bw1.Write("Accept");
//        break;// sonrakı hissəyə keçmək üçün break əlavə etdim
//    }
//    break;// sonrakı hissəyə keçmək üçün break əlavə etdim
//}

//#endregion
#endregion

/*
 

                                                                                     UdpClient example

UdpClient classı da TcpClient və TcpListener kimi Socket classının daha yüksək səviyyəli abstraksiyasıdır. Bu class UDP protokolunu istifadə edərək şəbəkə proqramlaşdırmanı asanlaşdırır.
Burada Listener classına ehtiyyac duyulmur çünki UdpClient həm göndərmək həm də qəbul etmək üçün istifadə oluna bilər. Və bizə bu məlumatın gedib getməməsi məlumatı lazım deyil.


*/

#region UdpClient
//#region UdpClient client side
//// UDP müştəri obyektini yaradırıq
//var client = new UdpClient();

//// Serverə qoşulmaq üçün ünvan (localhost:27001)
//var connectionEndPoint = new IPEndPoint(IPAddress.Loopback, 27001);

//// Göndəriləcək mesajların siyahısı (ASCII art şəkilləri)
//List<string> messages = [
//    @"/\________",
//    @"_/\____/\_",
//    @"__/\______",
//    @"___/\_____",
//    @"____/\____",
//    @"_____/\___",
//    @"______/\__",
//    @"_______/\_",
//    @"__/\____/\",
//    @"_________/",
//    @"__________",
//    @"\_________"
//];

//// Mesajları göndərmək üçün sayğac
//var i = 0;

//// Göndəriləcək byte massiv
//byte[] bytes = default!;

//// Sonsuz dövr
//while (true)
//{
//    // Siyahıdan bir mesaj götürürük (modulo ilə dövr edir)
//    bytes = Encoding.UTF8.GetBytes(messages[i++ % messages.Count]);

//    // Mesajı UDP ilə serverə göndəririk
//    client.Send(bytes, bytes.Length, connectionEndPoint);

//    // 100 ms gözləyirik (animasiya effekti üçün)
//    Thread.Sleep(100);

//    // break əlavə etmisən → dövrü qırır və bir dəfəlik mesaj göndərilir
//    break;
//}

//#endregion
//#region UdpClient listener side
//// UDP server yaradılır və 27001 portunda qulaq asır
//var listener = new UdpClient(27001);

//// Hər hansı clientdən mesajı qəbul etmək üçün "endpoint" yaradılır
//var remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

//// Mesajı saxlamaq üçün dəyişən
//var message = string.Empty;

//// Sonsuz dövr
//while (true)
//{
//    // Müştəridən UDP paketi qəbul edilir
//    var bytess = listener.Receive(ref remoteEndPoint);

//    // Byte-ları UTF8 string-ə çeviririk
//    message = Encoding.UTF8.GetString(bytess);

//    // Gələn mesajı göndərənin IP və portu ilə birlikdə ekrana yazdırırıq
//    Console.WriteLine($"{remoteEndPoint.Address}:{remoteEndPoint.Port}  {message}");

//    // 100 ms gözləyirik (animasiya effekti üçün)
//    Thread.Sleep(100);

//    // Konsolu təmizləyirik (hər mesaj yeni sətirdə yox, eyni yerdə görünsün deyə)
//    Console.Clear();

//    // break → yalnız bir dəfə mesaj qəbul edib dayanır
//    break;
//}

//#endregion
#endregion

/*

























































































































 
 */