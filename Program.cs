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


                                                                                    HTTP 

HTTP - (HyperText Transfer Protocol) - Web səhifələrin brauzer və server arasında ötürülməsi üçün əsas protokoldur. Bu protokolun əsas məqsədi web səhifələrin yüklənməsini təmin etməkdir.
HTTP 80-ci portu istifadə edir. HTTP protokolu stateless-dir yəni hər sorğu müstəqildir və əvvəlki sorğularla əlaqəsi yoxdur.
HTTP TCP üzərində işləyir və məlumatları açıq mətndə ötürür. Bu səbəbdən HTTP istifadə edərkən məlumatların təhlükəsizliyi təmin edilmir.

HTTPS - (HTTP Secure) - HTTP-nin şifrələnmiş versiyasıdır. Məlumatların təhlükəsiz ötürülməsini təmin edir. HTTPS 443-cü portu istifadə edir.
HTTPS TCP/UDP üzərində işləyir və məlumatları SSL/TLS vasitəsilə şifrələyir. Bu səbəbdən HTTPS istifadə edərkən məlumatların təhlükəsizliyi təmin edilir.

HTTP iki hissədən ibarətdir. Request və Response.

Request - İstək - Bu hissə brauzerdən serverə göndərilən məlumatları ehtiva edir. Request hissəsi aşağıdakı elementlərdən ibarətdir:

1. Request Line - İstək sətiri - Bu sətir HTTP metodunu, URL-i və HTTP versiyasını ehtiva edir. Məsələn, GET /index.html HTTP/1.1
Burada methodlar var ki, bunlar vasitəsilə biz serverə nə etmək istədiyimizi bildiririk.
1. GET - Bu metod serverdən məlumatları əldə etmək üçün istifadə olunur. Məsələn, bir veb səhifəni yükləmək üçün GET metodu istifadə olunur.
2. POST - Bu metod serverə məlumat göndərmək üçün istifadə olunur. Məsələn, bir formu doldurub göndərmək üçün POST metodu istifadə olunur.
3. PUT - Bu metod serverdə mövcud olan məlumatları yeniləmək üçün istifadə olunur. Məsələn, bir istifadəçi profilini yeniləmək üçün PUT metodu istifadə olunur.
4. DELETE - Bu metod serverdə mövcud olan məlumatları silmək üçün istifadə olunur. Məsələn, bir istifadəçi hesabını silmək üçün DELETE metodu istifadə olunur.
5. HEAD - Bu metod serverdən yalnız başlıqları əldə etmək üçün istifadə olunur. Məsələn, bir faylın mövcud olub-olmadığını yoxlamaq üçün HEAD metodu istifadə olunur.
6. OPTIONS - Bu metod serverin dəstəklədiyi HTTP metodlarını əldə etmək üçün istifadə olunur. Məsələn, bir resursun hansı metodlarla işlədiyini yoxlamaq üçün OPTIONS metodu istifadə olunur.
7. PATCH - Bu metod serverdə mövcud olan məlumatların bir hissəsini yeniləmək üçün istifadə olunur. Məsələn, bir istifadəçi profilinin yalnız bəzi sahələrini yeniləmək üçün PATCH metodu istifadə olunur.
8. CONNECT - Bu metod serverə bir tunel yaratmaq üçün istifadə olunur. Məsələn, HTTPS bağlantısı yaratmaq üçün CONNECT metodu istifadə olunur.

2. Headers - Başlıqlar - Bu hissə əlavə məlumatları ehtiva edir. Məsələn, User-Agent, Accept, Host və s. Burada qəbul edən serverə əlavə məlumatlar ötürülür.
Məsələn qısa bir nümunə:
Host: www.example.com - Bu başlıq serverə hansı domenə müraciət edildiyini bildirir.
Accept: text/html,application/xhtml+xml,application/xml;q=0.9 - Bu başlıq serverə hansı növ məzmunun qəbul edildiyini bildirir.
Accept - Language: en-US - Bu başlıq serverə hansı dilin üstünlük verildiyini bildirir.
Accept - Encoding: gzip, deflate - Bu başlıq serverə hansı sıxılma alqoritmlərinin qəbul edildiyini bildirir.
User - Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 - Bu başlıq serverə istifadəçinin brauzer və əməliyyat sistemi haqqında məlumat verir.
Content-Length: 35 - Bu başlıq serverə göndərilən məlumatın uzunluğunu bildirir.

Bu hissədə biz Accept: text/html,application/xhtml+xml,application/xml;q=0.9  bu cür mesajla qarşılaşırıq ki burada serverin hansı növ məlumatı qəbul etdiyini bildirir. 
Və bu tiplər Media Type və ya MIME Type adlanır. Media Type - Məlumat növü - Bu, internet üzərindən ötürülən məlumatların formatını müəyyən edən standartdır. 
Syntax - type/subtype - Burada type əsas növü, subtype isə alt növü göstərir. Yəni text/html - burada text əsas növü, html isə alt növüdür.
Məsələn, ən çox istifadə olunan Media Type-lar:
.sec - audio/sec - audio faylları üçün
.avi - video/x-msvideo - video faylları üçün
.jpg - image/jpeg - şəkil faylları üçün
.png - image/png - şəkil faylları üçün
.gif - image/gif - şəkil faylları üçün
.css - text/css - CSS faylları üçün
.js - application/javascript - JavaScript faylları üçün
.json - application/json - JSON faylları üçün
.xml - application/xml - XML faylları üçün
.plain - text/plain - sadə mətn faylları üçün
.html - text/html - HTML faylları üçün və digərləri.

3. Body - Bədən - Bu hissə əlavə məlumatları ehtiva edir. Məsələn, POST sorğularında form məlumatları bu hissədə olur. Yəni bu hissə sorğu ilə birlikdə göndərilən məlumatları ehtiva edir.
Burada göndərilən data key-value cütlükləri şəklində olur. Məsələn, username=admin&password=123456


Response - Cavab - Bu hissə serverdən brauzerə göndərilən məlumatları ehtiva edir. Response hissəsi aşağıdakı elementlərdən ibarətdir:

1. Status Line - Status sətiri - Bu sətir HTTP versiyasını, status kodunu və status mesajını ehtiva edir. Məsələn, HTTP/1.1 200 OK
*/
#region Status
/*
Status - Vəziyyət - Bu, serverin sorğuya necə cavab verdiyini göstərən üçrəqəmli koddur. Status kodları beş əsas kateqoriyaya bölünür:
1. 1xx - Informasiya kodları(Informational) - Bu kodlar sorğunun qəbul edildiyini və işlənməyə davam edildiyini göstərir. Məsələn, 100 Continue, 101 Switching Protocols.
100 - Continue - Bu kod serverin sorğunu qəbul etdiyini və işləməyə başladığını göstərir. Bu, müştəriyə sorğunun davam etdirilməsi üçün siqnal verir.
101 - Switching Protocols - Bu kod serverin sorğunu qəbul etdiyini və işləməyə başladığını göstərir. Bu, müştəriyə sorğunun davam etdirilməsi üçün siqnal verir.
102 - Processing - Bu kod serverin sorğunu qəbul etdiyini və işləməyə başladığını göstərir. Bu, müştəriyə sorğunun davam etdirilməsi üçün siqnal verir.
103 - Early Hints - Bu kod serverin sorğunu qəbul etdiyini və işləməyə başladığını göstərir. Bu, müştəriyə sorğunun davam etdirilməsi üçün siqnal verir.

2. 2xx - Uğur kodları(Success) - Bu kodlar sorğunun uğurla yerinə yetirildiyini göstərir. Məsələn, 200 OK, 201 Created, 204 No Content.
200 - OK - Bu kod sorğunun uğurla yerinə yetirildiyini göstərir. Məsələn, bir veb səhifə uğurla yüklənibsə, server 200 OK cavabını göndərir.
201 - Created - Bu kod sorğunun uğurla yerinə yetirildiyini və yeni bir resursun yaradıldığını göstərir. Məsələn, bir istifadəçi uğurla yaradılıbsa, server 201 Created cavabını göndərir.
202- Accepted - Bu kod sorğunun qəbul edildiyini, lakin hələ tam yerinə yetirilmədiyini göstərir. Məsələn, bir işin növbəyə alındığını göstərmək üçün istifadə olunur.
203 - Non-Authoritative Information - Bu kod sorğunun uğurla yerinə yetirildiyini, lakin cavabın orijinal serverdən gəlmədiyini göstərir. Məsələn, bir proxy server vasitəsilə əldə edilən məlumatlar üçün istifadə olunur.
205- Reset Content - Bu kod sorğunun uğurla yerinə yetirildiyini və müştərinin formu sıfırlaması lazım olduğunu göstərir. Məsələn, bir form uğurla göndərildikdən sonra istifadəçiyə formu təmizləməsi üçün siqnal verir.
206 - Partial Content - Bu kod sorğunun uğurla yerinə yetirildiyini və yalnız sorğunun bir hissəsinin göndərildiyini göstərir. Məsələn, böyük faylların hissə-hissə yüklənməsi üçün istifadə olunur.
207 - Multi-Status - Bu kod sorğunun uğurla yerinə yetirildiyini və bir neçə statusun olduğunu göstərir. Məsələn, WebDAV əməliyyatları üçün istifadə olunur.
208 - Already Reported - Bu kod sorğunun uğurla yerinə yetirildiyini və resursun artıq hesabat verildiyini göstərir. Məsələn, WebDAV əməliyyatları üçün istifadə olunur.
226 - IM Used - Bu kod sorğunun uğurla yerinə yetirildiyini və serverin IM (Instance Manipulation) istifadə etdiyini göstərir. Məsələn, HTTP Delta Encoding üçün istifadə olunur.

3. 3xx - Yönləndirmə kodları(Redirection) - Bu kodlar əlavə hərəkətlərin lazım olduğunu göstərir. Məsələn, 301 Moved Permanently, 302 Found, 304 Not Modified.
300 - Multiple Choices - Bu kod sorğunun bir neçə mümkün cavabı olduğunu göstərir. Məsələn, bir resursun bir neçə versiyası varsa, server 300 Multiple Choices cavabını göndərir.
301 - Moved Permanently - Bu kod sorğunun daimi olaraq yeni bir URL-ə yönləndirildiyini göstərir. Məsələn, bir veb səhifə daimi olaraq yeni bir URL-ə köçürüldükdə, server 301 Moved Permanently cavabını göndərir.
302 - Found - Bu kod sorğunun müvəqqəti olaraq yeni bir URL-ə yönləndirildiyini göstərir. Məsələn, bir veb səhifə müvəqqəti olaraq yeni bir URL-ə köçürüldükdə, server 302 Found cavabını göndərir.
303 - See Other - Bu kod sorğunun başqa bir URL-ə yönləndirildiyini göstərir. Məsələn, bir POST sorğusundan sonra istifadəçini başqa bir səhifəyə yönləndirmək üçün istifadə olunur.
304 - Not Modified - Bu kod sorğunun uğurla yerinə yetirildiyini, lakin resursun dəyişmədiyini göstərir. Məsələn, brauzer önbellekte saxlanılan bir resursu yenidən yükləmək istədikdə, server 304 Not Modified cavabını göndərir.
305 - Use Proxy - Bu kod sorğunun bir proxy server vasitəsilə yerinə yetirilməsi lazım olduğunu göstərir. Məsələn, müəyyən resurslara yalnız proxy vasitəsilə daxil olmaq mümkündürsə, server 305 Use Proxy cavabını göndərir.
306 - Unused - Bu kod artıq istifadə olunmur və gələcəkdə istifadə edilməyəcəkdir.
307 - Temporary Redirect - Bu kod sorğunun müvəqqəti olaraq yeni bir URL-ə yönləndirildiyini göstərir. Məsələn, bir veb səhifə müvəqqəti olaraq yeni bir URL-ə köçürüldükdə, server 307 Temporary Redirect cavabını göndərir.
308 - Permanent Redirect - Bu kod sorğunun daimi olaraq yeni bir URL-ə yönləndirildiyini göstərir. Məsələn, bir veb səhifə daimi olaraq yeni bir URL-ə köçürüldükdə, server 308 Permanent Redirect cavabını göndərir.

4. 4xx - Müştəri səhvi kodları(Client Error) - Bu kodlar sorğuda səhv olduğunu göstərir. Məsələn, 400 Bad Request, 401 Unauthorized, 403 Forbidden, 404 Not Found.
400 - Bad Request - Bu kod sorğunun düzgün olmadığını göstərir. Məsələn, sintaksis səhvləri və ya düzgün olmayan parametrlər varsa, server 400 Bad Request cavabını göndərir.
401 - Unauthorized - Bu kod sorğunun icazəsiz olduğunu göstərir. Məsələn, istifadəçi autentifikasiya olunmayıbsa, server 401 Unauthorized cavabını göndərir.
402 - Payment Required - Bu kod hələ geniş istifadə olunmur və gələcəkdə istifadə edilə bilər.
403 - Forbidden - Bu kod sorğunun qadağan edildiyini göstərir. Məsələn, istifadəçi müəyyən resursa daxil olmaq icazəsi yoxdursa, server 403 Forbidden cavabını göndərir.
404 - Not Found - Bu kod sorğunun tapılmadığını göstərir. Məsələn, tələb olunan resurs mövcud deyilsə, server 404 Not Found cavabını göndərir.
405 - Method Not Allowed - Bu kod sorğunun istifadə etdiyi metodun qadağan edildiyini göstərir. Məsələn, bir resurs yalnız GET metodu ilə əldə edilə bilərsə, server 405 Method Not Allowed cavabını göndərir.
406 - Not Acceptable - Bu kod sorğunun qəbul edilə bilmədiyini göstərir. Məsələn, müştərinin qəbul etdiyi media növü serverdə mövcud deyilsə, server 406 Not Acceptable cavabını göndərir.
407 - Proxy Authentication Required - Bu kod sorğunun proxy server vasitəsilə autentifikasiya olunması lazım olduğunu göstərir. Məsələn, müəyyən resurslara yalnız proxy vasitəsilə daxil olmaq mümkündürsə, server 407 Proxy Authentication Required cavabını göndərir.
408 - Request Timeout - Bu kod sorğunun vaxtının bitdiyini göstərir. Məsələn, müştəri sorğunu çox uzun müddət ərzində göndərməyibsə, server 408 Request Timeout cavabını göndərir.
409 - Conflict - Bu kod sorğunun serverdə mövcud olan resursla ziddiyyət təşkil etdiyini göstərir. Məsələn, eyni adda iki resurs yaratmağa çalışdıqda, server 409 Conflict cavabını göndərir.
410 - Gone - Bu kod sorğunun daimi olaraq mövcud olmadığını göstərir. Məsələn, bir resurs artıq mövcud deyilsə, server 410 Gone cavabını göndərir.
411 - Length Required - Bu kod sorğunun Content-Length başlığının tələb olunduğunu göstərir. Məsələn, server müəyyən resurslara daxil olmaq üçün Content-Length başlığını tələb edirsə, server 411 Length Required cavabını göndərir.
412 - Precondition Failed - Bu kod sorğunun əvvəlcədən müəyyən edilmiş şərtləri ödəmədiyini göstərir. Məsələn, müştəri If-Match başlığını istifadə edərək resursun müəyyən bir versiyasını tələb edirsə və resursun versiyası uyğun deyilsə, server 412 Precondition Failed cavabını göndərir.
413 - Payload Too Large - Bu kod sorğunun çox böyük olduğunu göstərir. Məsələn, müştəri serverin qəbul edə biləcəyindən daha böyük bir fayl göndərməyə çalışırsa, server 413 Payload Too Large cavabını göndərir.
414 - URI Too Long - Bu kod sorğunun URI-nin çox uzun olduğunu göstərir. Məsələn, müştəri çox uzun bir URL göndərməyə çalışırsa, server 414 URI Too Long cavabını göndərir.
415 - Unsupported Media Type - Bu kod sorğunun istifadə etdiyi media növünün server tərəfindən dəstəklənmədiyini göstərir. Məsələn, müştəri serverin qəbul edə bilmədiyi bir media növü göndərməyə çalışırsa, server 415 Unsupported Media Type cavabını göndərir.
416 - Range Not Satisfiable - Bu kod sorğunun tələb etdiyi aralığın mövcud olmadığını göstərir. Məsələn, müştəri mövcud olmayan bir faylın müəyyən bir hissəsini tələb edirsə, server 416 Range Not Satisfiable cavabını göndərir.
417 - Exception Failed - Bu kod sorğunun gözlənilən şərtləri ödəmədiyini göstərir. Məsələn, müştəri serverin gözlədiyi bir başlıq və ya parametri göndərməyibsə, server 417 Expectation Failed cavabını göndərir.
418 - I'm a teapot - Bu kod HTTP protokolunun bir hissəsi olaraq yaradılmışdır, lakin real dünyada istifadə edilmir. Bu kod 1998-ci ildə April Fools' Day üçün yaradılmışdır və "Mən bir çaynikəm" mənasını verir.
421 - Misdirected Request - Bu kod sorğunun düzgün serverə yönləndirilmədiyini göstərir. Məsələn, müştəri bir serverə qoşulmaq istədikdə, lakin server bu sorğunu qəbul edə bilmirsə, server 421 Misdirected Request cavabını göndərir.
422 - Unprocessable Entity - Bu kod sorğunun düzgün formatda olduğunu, lakin məntiqi səhvlər ehtiva etdiyini göstərir. Məsələn, müştəri serverə düzgün formatda bir JSON göndərsə də, JSON-un məzmunu server tərəfindən işlənə bilməzsə, server 422 Unprocessable Entity cavabını göndərir.
423 - Locked - Bu kod sorğunun tələb etdiyi resursun kilidləndiyini göstərir. Məsələn, müştəri bir faylı redaktə etməyə çalışırsa, lakin fayl başqa bir istifadəçi tərəfindən kilidlənibsə, server 423 Locked cavabını göndərir.
424 - Failed Dependency - Bu kod sorğunun tələb etdiyi əməliyyatın başqa bir əməliyyata bağlı olduğunu göstərir və həmin əməliyyat uğursuz olubsa, server 424 Failed Dependency cavabını göndərir.
425 - Too Early - Bu kod sorğunun çox erkən olduğunu göstərir. Məsələn, müştəri serverin hazır olmadığı bir əməliyyatı yerinə yetirməyə çalışırsa, server 425 Too Early cavabını göndərir.
426 - Upgrade Required - Bu kod sorğunun daha yüksək bir protokol versiyasına yüksəldilməsini tələb edir. Məsələn, müştəri HTTP/1.1 istifadə edirsə və server yalnız HTTP/2-ni dəstəkləyirsə, server 426 Upgrade Required cavabını göndərir.
428 - Precondition Required - Bu kod sorğunun əvvəlcədən müəyyən edilmiş şərtləri ödəməsini tələb edir. Məsələn, server müəyyən resurslara daxil olmaq üçün müştərinin If-Match başlığını istifadə etməsini tələb edirsə, server 427 Precondition Required cavabını göndərir.
429 - Too Many Requests - Bu kod müştərinin çox sayda sorğu göndərdiyini göstərir və serverin müvəqqəti olaraq müştərinin sorğularını qəbul etmədiyini bildirir. Məsələn, bir API-ə çox sayda sorğu göndərildikdə, server 429 Too Many Requests cavabını göndərir.
431 - Request Header Fields Too Large - Bu kod sorğunun başlıq sahələrinin çox böyük olduğunu göstərir. Məsələn, müştəri çox sayda və ya çox böyük başlıq sahələri göndərməyə çalışırsa, server 430 Request Header Fields Too Large cavabını göndərir.
451 - Unavailable For Legal Reasons - Bu kod sorğunun hüquqi səbəblərdən mövcud olmadığını göstərir. Məsələn, bir resurs müəyyən bir ölkədə qanuni olaraq mövcud deyilsə, server 451 Unavailable For Legal Reasons cavabını göndərir.
499 - Client Closed Request - Bu kod müştərinin sorğunu bağladığını göstərir. Məsələn, müştəri sorğunu göndərdikdən sonra əlaqəni kəsərsə, server 499 Client Closed Request cavabını göndərir.

5. 5xx - Server səhvi kodları(Server Error) - Bu kodlar serverdə səhv olduğunu göstərir. Məsələn, 500 Internal Server Error, 502 Bad Gateway, 503 Service Unavailable.
500 - Internal Server Error - Bu kod serverdə gözlənilməz bir səhv olduğunu göstərir. Məsələn, serverdə proqramlaşdırma səhvləri və ya resurs çatışmazlığı varsa, server 500 Internal Server Error cavabını göndərir.
501 - Not Implemented - Bu kod serverin sorğunun tələb etdiyi funksiyanı dəstəkləmədiyini göstərir. Məsələn, server müəyyən bir HTTP metodunu dəstəkləmirsə, server 501 Not Implemented cavabını göndərir.
502 - Bad Gateway - Bu kod serverin başqa bir serverdən düzgün cavab ala bilmədiyini göstərir. Məsələn, bir proxy server vasitəsilə sorğu göndərildikdə və proxy server arxa planda olan serverdən düzgün cavab ala bilmirsə, server 502 Bad Gateway cavabını göndərir.
503 - Service Unavailable - Bu kod serverin müvəqqəti olaraq mövcud olmadığını göstərir. Məsələn, server texniki xidmət və ya yüksək yüklənmə səbəbindən müvəqqəti olaraq mövcud deyilsə, server 503 Service Unavailable cavabını göndərir.
504 - Gateway Timeout - Bu kod serverin başqa bir serverdən cavab ala bilmədiyini göstərir. Məsələn, bir proxy server vasitəsilə sorğu göndərildikdə və proxy server arxa planda olan serverdən cavab ala bilmirsə, server 504 Gateway Timeout cavabını göndərir.
505 - HTTP Version Not Supported - Bu kod serverin sorğunun tələb etdiyi HTTP versiyasını dəstəkləmədiyini göstərir. Məsələn, müştəri HTTP/2 istifadə edirsə və server yalnız HTTP/1.1-i dəstəkləyirsə, server 505 HTTP Version Not Supported cavabını göndərir.
507 - Insufficient Storage - Bu kod serverin sorğunu yerinə yetirmək üçün kifayət qədər yaddaşa malik olmadığını göstərir. Məsələn, serverdə yaddaş çatışmazlığı varsa, server 507 Insufficient Storage cavabını göndərir.
508 - Loop Detected - Bu kod serverin sorğunu yerinə yetirərkən sonsuz dövrə düşdüyünü göstərir. Məsələn, bir WebDAV əməliyyatı sonsuz dövrə düşərsə, server 508 Loop Detected cavabını göndərir.
510 - Not Extended - Bu kod sorğunun əlavə genişləndirmələr tələb etdiyini göstərir. Məsələn, müştəri serverin tələb etdiyi əlavə başlıqları və ya parametrləri göndərməyibsə, server 510 Not Extended cavabını göndərir.
511 - Network Authentication Required - Bu kod sorğunun şəbəkə autentifikasiyası tələb etdiyini göstərir. Məsələn, müştəri müəyyən bir şəbəkəyə daxil olmaq üçün autentifikasiya olunmalıdırsa, server 511 Network Authentication Required cavabını göndərir.
599 - Network Connect Timeout Error - Bu kod serverin şəbəkə bağlantısında vaxt aşımı olduğunu göstərir. Məsələn, server şəbəkə bağlantısını qura bilmirsə, server 599 Network Connect Timeout Error cavabını göndərir.
*/
#endregion
/*
2. Headers - Başlıqlar - Bu hissə əlavə məlumatları ehtiva edir. Məsələn, Content-Type, Content-Length, Server və s. Burada serverdən gələn əlavə məlumatlar ötürülür.
Date: Mon, 27 Nov 2023 12:00:00 GMT - Bu başlıq serverin cavabı göndərdiyi tarixi və vaxtı bildirir.
Server: Apache/2.4.41 (Ubuntu) - Bu başlıq serverin proqram təminatı və versiyasını bildirir.
Last-Modified: Mon, 27 Nov 2023 10:00:00 GMT - Bu başlıq resursun son dəyişdirilmə tarixini bildirir.
ETag: "5d8c72a5-3f6-4d8b-9f6-3f6c72a5e3f6" - Bu başlıq resursun unikal identifikatorunu bildirir.
Accept-Ranges: bytes - Bu başlıq serverin byte aralıqlarını dəstəklədiyini bildirir.
Content-Length: 3495 - Bu başlıq serverin göndərdiyi məlumatın uzunluğunu bildirir.
Connection: keep-alive - Bu başlıq serverin əlaqəni açıq saxladığını bildirir.
Content-Type: text/html; charset=UTF-8 - Bu başlıq serverin göndərdiyi məlumatın növünü və kodlaşdırmasını bildirir.
3. Body - Bədən - Bu hissə serverdən gələn əsas məlumatları ehtiva edir. Məsələn, HTML sənədləri, şəkillər, videolar və s. Yəni bu hissə cavab ilə birlikdə göndərilən məlumatları ehtiva edir.


İndi gəlin code example-a baxaq:
                                                                            HTTP code example:
*/
#region Deprecated classes

//var client  = new WebClient();
// Deprecated classes - Köhnəlmiş classlardır ki bu classlar artıq istifadə olunmur və gələcəkdə istifadə edilməyəcəkdir. Amma aktiv olma səbəbləri bundadır ki, bəzi köhnə sistemlərdə bu classlar istifadə olunur və
// onlar hələ də işlək vəziyyətdədirlər. Amma yeni layihələrdə bu classlardan istifadə etmək tövsiyə olunmur.

#endregion


#region HTTP Client

//var client = new HttpClient(); // HttpClient obyektini yaradırıq Bu obyekt daxilində lazım olan metodlar mövcuddur ki, bu metodlar vasitəsilə biz HTTP sorğuları göndərə və cavabları ala bilərik.
//var requestMessage = new HttpRequestMessage // HttpRequestMessage obyektini yaradırıq Bu obyekt daxilində HTTP sorğusunun bütün elementləri mövcuddur.
//{
//    Method = HttpMethod.Get, // Sorğu metodunu təyin edirik (GET, POST, PUT, DELETE və s.)
//    RequestUri = new Uri("https://google.com") // Sorğu URL-ni təyin edirik
//};

//requestMessage.Headers.Add("Accept", "text/html"); // Başlıqları əlavə edirik (məsələn, Accept, User-Agent və s.))

//var response = await client.SendAsync(requestMessage); // Sorğunu göndəririk və cavabı alırıq (asenkron metod olduğu üçün await istifadə edirik)
//                                                       // Burada gördüyümüz SendAsync methodu asinxron methoddur amma requestMessage daxilində methodu təyin etdiyimizə görə hansı methoddan istifadə edəcəyimizi bilirik və ona uyğun olaraq sorğunu göndərir. və
//                                                       // SendAsync yerinə istifadə olunan methoda uyğun Method yazıla bilər məsələn: GetAsync, PostAsync, PutAsync, DeleteAsync və s. Məsələn, əgər method Post olsaydı onda PostAsync istifadə olunacaqdı.
//                                                       // Burada bizə HttpResponseMessage obyekt qaytarılır ki, bu obyekt daxilində cavabın bütün elementləri mövcuddur.

////Console.WriteLine(response); // Cavabı ekrana yazdırırıq (status kodu, başlıqlar və s.)
////Console.WriteLine(response.Headers); // Cavabın başlıqlarını ekrana yazdırırıq
////Console.WriteLine(response.RequestMessage); // Göndərilən sorğunu ekrana yazdırırıq
////Console.WriteLine(response.StatusCode); // Cavabın status kodunu ekrana yazdırırıq (məsələn, 200 OK, 404 Not Found və s.)
////Console.WriteLine(response.Content); // Cavabın məzmununu ekrana yazdırırıq (məsələn, HTML sənədi, JSON və s.)

#endregion
#region Listener side
//var listener = new HttpListener(); // HttpListener obyektini yaradırıq Bu obyekt daxilində HTTP serverin bütün funksiyaları mövcuddur.
//listener.Prefixes.Add("http://localhost:27001/"); // Serverin qulaq asacağı ünvanı əlavə edirik (məsələn, http://localhost:27001/)
//listener.Start(); // Serveri işə salırıq

//while (true)
//{
//    var context = listener.GetContext(); // Yeni sorğunu qəbul edirik (bloklayıcı metod olduğu üçün sorğu gələnə qədər gözləyir)
//    // Burada aldığımız HttpListenerContext obyektidir ki, bu obyekt daxilində request və response obyektləri mövcuddur. və biz bu obyektlər vasitəsilə sorğunu oxuya və cavab yaza bilərik.
//    var request = context.Request; // Sorğunu əldə edirik
//    var responseL = context.Response; // Cavabı əldə edirik
//    Console.WriteLine(request.RawUrl); // Sorğunun saf URL-ni ekrana yazdırırıq (buraya sorğu ilə birlikdə göndərilən parametrlər də daxildir) buda query string adlanır.
//    // Syntax: (?key1=value1&key2=value2&....//)  davam edir. &(Ampersand) işarəsi ilə ayrılır.
//    // Indi gəlin baxaq görək bu dataları necə harada istifadə edə bilərik.
//    Console.WriteLine(request.QueryString); // Burada biz class alırıq ki, bu class daxilində bizə göndərilən bütün parametrlər mövcuddur.
//    foreach (var key in request.QueryString.AllKeys) // Bütün parametrləri dövr edirik
//    {
//        Console.WriteLine($"{key}: {request.QueryString[key]}"); // Hər bir parametrin adını və dəyərini ekrana yazdırırıq
//    }

//    responseL.AddHeader("Content=Type", "text/plain");
//    StreamWriter writer = new StreamWriter(responseL.OutputStream);
//    var login = request.QueryString["login"];
//    //writer.Write($"Welcome {login}");
//    // Gəlin indi HTML code göndərək baxaq
//    writer.Write($"<h1 style='color:blue'>Welcome {login}</h1>");// HTML code göndəririk Amma hal hazırda
//                                                                 // brauzer bunu HTML kimi qəbul etmir çünki biz başlıqda Content-Type: text/plain göndərmişik.
//                                                                 // Yəni məlumatın növü plain text-dir. Amma biz heçnə yazmasaqda default olaraq text/html göndərilir.
//    writer.Close(); // Cavabı yazırıq və axını bağlayırıq ki, bu zaman cavab müştəriyə göndərilir

//}
#endregion

#region client Side with API
//using System.Text.Json; 
//// JSON formatında gələn məlumatları obyektə çevirmək (deserializasiya) və ya obyektləri JSON-a çevirmək üçün istifadə olunur.

//var client = new HttpClient();
//// HTTP sorğuları göndərmək və cavab almaq üçün istifadə olunan əsas sinifdir.
//// Məsələn, GET, POST, PUT, DELETE kimi sorğular göndərə bilər.

//var uri = new Uri("https://jsonplaceholder.typicode.com/posts");
//// Əlaqə qurulacaq serverin ünvanını göstərir (burada test üçün JSONPlaceholder API istifadə olunur).

//var message = new HttpRequestMessage
//{
//    Method = HttpMethod.Get,   // Sorğu növünü GET kimi təyin edirik (yəni məlumat istəyirik).
//    RequestUri = uri           // Sorğu göndəriləcək ünvanı göstəririk.
//};
//// HttpRequestMessage obyektini yaradırıq – bu, HTTP sorğusunun bütün detallarıdır (metod, URL, başlıqlar və s.)

////var response = await client.SendAsync(message);
//// Yuxarıdakı sətir alternativdir: message obyektini birbaşa göndərmək üçündür.
//// Amma aşağıda daha sadə variant olan GetAsync() istifadə olunub.

//// .GetAsync(), PostAsync(), PutAsync(), PatchAsync(), DeleteAsync()
//// HttpClient sinifinin müxtəlif HTTP metodları üçün hazır funksiyalarıdır.

//var response = await client.GetAsync(uri);
//// Bu sətir serverə GET sorğusu göndərir və cavabı (response) alır.

//var json = await response.Content.ReadAsStringAsync();
//// Cavabın (response.Content) içindəki məlumatı oxuyur və JSON formatında string kimi əldə edir.

//var posts = JsonSerializer.Deserialize<List<Post>>(json);
//// JSON string məlumatı C# obyektlərinə çevirir.
//// Burada `Post` sinifindən ibarət List (yəni siyahı) yaradılır.
//// Məsələn, hər postun title, body, id və s. olacaq.

//posts!.ForEach(Console.WriteLine);
//// Nəticədə yaranan siyahıdakı bütün postları ekrana çap edir.
//// `!` null olmadığını göstərir (null-check üçün).

#endregion


/*


Casting mövzusuna keçməzdən əvvəl gəlin IP classification mövzusuna baxaq.
                                                                                                

                                                                                            IP Classes

IP ünvan sinifləri - IP ünvanları bir neçə sinifə bölünür ki bu siniflərə əsasən biz şəbəkələrin ölçülərini və istifadə məqsədini müəyyən edirik. Əsasən 5 sinif mövcuddur: A, B, C, D və E.
A sinfi - Bu sinif ən böyük şəbəkələr üçün nəzərdə tutulub. A sinifində ilk oktet 1-126 arasında dəyişir. Məsələn, 1.0.0.0 - 127.255.255.255 - ə qədər olan ünvanlar A sinifinə aiddir. Bu sinifdə 16 milyonadək host (cihaz) ola bilər.
Əsasən böyük şirkətlər və təşkilatlar bu sinifdən istifadə edir.

B sinfi - Bu sinif orta ölçülü şəbəkələr üçün nəzərdə tutulub. B sinifində ilk oktet 128-191 arasında dəyişir. Məsələn, 128.0.0.0 - 191.255.255.255 - ə qədər olan ünvanlar B sinifinə aiddir. Bu sinifdə 65 minadək host ola bilər.

C sinfi - Bu sinif kiçik ölçülü şəbəkələr üçün nəzərdə tutulub. C sinifində ilk oktet 192-223 arasında dəyişir. Məsələn, 192.0.0.0 - 223.255.255.255 -ə qədər olan ünvanlar C sinifinə aiddir. Bu sinifdə 254-ə qədər host ola bilər. 

D sinfi - Bu sinif multicast ünvanlar üçün nəzərdə tutulub. D sinifində ilk oktet 224-239 arasında dəyişir. 

E sinfi - Bu sinif gələcək istifadə üçün nəzərdə tutulub və hələ geniş istifadə olunmur. E sinifində ilk oktet 240-255 arasında dəyişir. 

Indi classification məsələsi biraz əhəmiyyətini itirdi çünki hal-hazırda IP ünvanların idarə olunması üçün CIDR (Classless Inter-Domain Routing) istifadə olunur ki, bu da siniflərdən asılı olmayaraq ünvanların daha səmərəli idarə olunmasını təmin edir.


                                                                                Casting(Unicast,Multicast,BroadCast)


Şəbəkədə cihazların bir-biri ilə ünsiyyət qurması üçün müxtəlif ünvanlama metodları istifadə olunur. Bu metodlar əsasən üç kateqoriyaya bölünür: Unicast, Multicast və Broadcast.
İndiyə qədər baxdığımız hissələr Unicast idi yəni bir cihazın sadəcə bir cihazı ilə əlaqə qurmasıdır.

Unicast - Bir cihazın birbaşa digər bir cihazla ünsiyyət qurmasıdır. Məsələn, bir kompüterin başqa bir kompüterə məlumat göndərməsi Unicast ünsiyyətidir. 
          Bu metodda məlumat yalnız təyinat ünvanına göndərilir və digər cihazlar bu məlumatı qəbul etmir.

Multicast - Bir cihazın müəyyən bir qrup cihazla ünsiyyət qurmasıdır. Məsələn, bir serverin müəyyən bir qrup müştəriyə məlumat göndərməsi Multicast ünsiyyətidir. 
            Bu metodda məlumat yalnız qrup üzvlərinə göndərilir və qrupda olmayan cihazlar bu məlumatı qəbul etmir. Bunu bir abunəlik sistemi kimi düşünə bilərik.
            Məsələn, IPTV xidmətləri Multicast istifadə edir ki, müəyyən bir kanala abunə olan istifadəçilərə eyni anda məlumat göndərilsin.

BroadCast - Bir cihazın şəbəkədəki bütün cihazlarla ünsiyyət qurmasıdır. Məsələn, bir kompüterin şəbəkədəki bütün digər kompüterlərə məlumat göndərməsi Broadcast ünsiyyətidir. 
            Bu metodda məlumat şəbəkədəki bütün cihazlara göndərilir və hər kəs bu məlumatı qəbul edə bilər. Məsələn, DHCP serveri IP ünvanlarını təyin etmək üçün Broadcast istifadə edir ki,
            şəbəkədəki bütün cihazlar bu məlumatı qəbul etsin.
Hər bir şəbəkənin ala biləcəyi sonuncu IP ünvan onun BroadCast ünvanıdır. Məsələn, əgər bir şəbəkənin IP ünvanı 272.168.1.0/24-dürsə, onun BroadCast ünvanı 272.168.1.255 olacaqdır.
IP ünvanların BroadCast ünvanları şəbəkədəki bütün cihazlara məlumat göndərmək üçün istifadə olunur. IP ünvanın hər bir okteti 1 bayt-dır və 8 bitdən ibarətdir. Və hər bir oktetin maksimum dəyəri 255-dir. 
Və BroadCast ünvanı təyin etmək üçün şəbəkənin sonuncu IP ünvanının bütün bitlərini 1 etmək lazımdır.

Masking - Maskalama - Bu, IP ünvanların şəbəkə və host hissələrini müəyyən etmək üçün istifadə olunan bir üsuldur. Maskalama vasitəsilə biz bilirik ki, bir IP ünvanın neçə biti şəbəkə hissəsini, neçə biti isə host hissəsini təşkil edir.
Məsələn, əgər bir IP ünvan 272.168.1.10/24-dürsə, burada /24 şəbəkə maskasını göstərir ki, bu da o deməkdir ki, ilk 24 bit (yəni ilk 3 oktet) şəbəkə hissəsini təşkil edir, son 8 bit (yəni sonuncu oktet) isə host hissəsini təşkil edir.
Hər bir şəbəkədə birinci ünvan şəbəkə ünvanıdır və sonuncu ünvan BroadCast ünvanıdır. Məsələn, əgər bir şəbəkənin IP ünvanı 272.168.1.0/24-dürsə, onun şəbəkə ünvanı 272.168.1.0, BroadCast ünvanı isə 272.168.1.255 olacaqdır.


BroadCast 2 cür olur: Directed BroadCast və Limited BroadCast.

Limited BroadCast - Bir şəbəkədə olan bir cihazın həmin şəbəkədə olan bütün cihazlara məlumat göndərməsidir. Məsələn, əgər bir şəbəkənin IP ünvanı 272.168.1.0/24-dürsə, onun Limited BroadCast ünvanı 272.168.1.255 olacaqdır.
                      Və bu ünvan vasitəsilə şəbəkədə olan bütün cihazlara məlumat göndərmək olar.

Directed BroadCast - Bir şəbəkədə olan bir cihazın başqa bir şəbəkədə olan bütün cihazlara məlumat göndərməsidir. Məsələn, əgər bir şəbəkənin IP ünvanı 272.168.1.0/24-dürsə, onun Directed BroadCast ünvanı 272.168.1.255 olacaqdır.
                       Və bu ünvan vasitəsilə həmin şəbəkədə olan bütün cihazlara məlumat göndərmək olar.

                                                                                            Code Example 

                                                                                            MultiCast
*/
#region Multicast
#region Client

//var client = new UdpClient();
//// UdpClient obyektini yaradırıq — bu obyekt UDP protokolu ilə mesaj göndərmək üçün istifadə olunur.

//client.MulticastLoopback = true;
//// True olduqda, göndərilən multicast mesajı eyni cihazda olan Listener tərəfindən də qəbul edilə bilər.

//var ip = IPAddress.Parse("224.0.0.1");
//// Multicast üçün istifadə olunan xüsusi IP aralığıdır (224.0.0.0 - 239.255.255.255).
//// Burada 224.0.0.1 multicast qrup ünvanıdır.

//var endPoint = new IPEndPoint(ip, 0);
//// Mesajın göndəriləcəyi ünvan və portu göstərir (burada port 0 qoyulub, yəni avtomatik təyin ediləcək).

//List<string> message = ["a", "d", "d", "a", "h"];
//// Göndəriləcək mesajların siyahısını yaradırıq.

//var i = 0;
//// Siyahı indekslənməsi üçün dəyişən.

//var length = message.Count;
//// Siyahıdakı elementlərin sayını alırıq.

//while (true)
//{
//    var data = Encoding.UTF8.GetBytes(message[i % length]);
//    // Siyahıdakı i-ci mesajı UTF8 formatında bayta çeviririk.
//    // i % length yazmağımızın səbəbi siyahının sonuna çatanda yenidən başa qayıtmaqdır.

//    client.Send(data, data.Length, endPoint);
//    // Multicast qrupuna (224.0.0.1) mesajı göndəririk.

//    break;
//    // Dövrü dayandırırıq (yəni tək mesaj göndərilir).
//}

#endregion

#region Listener 

//var listener = new UdpClient();
//// UDP üzərindən mesajları dinləmək üçün UdpClient obyektini yaradırıq.

//var multicastIp = IPAddress.Parse("224.0.0.1");
//// Eyni multicast IP ünvanını göstəririk ki, həmin qrupa qoşula bilək.

//listener.JoinMulticastGroup(multicastIp);
//// Listener bu multicast qrupuna qoşulur (yəni 224.0.0.1 ünvanındakı mesajları qəbul edəcək).

//var endPointL = new IPEndPoint(IPAddress.Any, 0);
//// Hər hansı IP-dən və hər hansı portdan gələn mesajı qəbul edə bilər.

//while (true)
//{
//    var receiveBuffer = listener.Receive(ref endPointL);
//    // UDP mesajını qəbul edir və bayt massivi kimi saxlayır.

//    var messageL = Encoding.UTF8.GetString(receiveBuffer);
//    // Bayt məlumatını UTF8 formatında string-ə çeviririk.

//    Console.WriteLine(messageL);
//    // Alınan mesajı ekrana çap edirik.
//}

#endregion


#endregion



//                                                                                              BroadCast   


#region BroadCast
#region Client
//var client = new UdpClient();
//// UDP ilə işləmək üçün UdpClient obyektini yaradırıq.

//client.EnableBroadcast = true;
//// Broadcast (yəni bütün lokal şəbəkəyə yayım) göndərməyə icazə veririk.
//// Bu olmadan 255-lə bitən IP-lərə mesaj göndərmək qadağandır.

//var ip = IPAddress.Parse("10.2.24.255");
//// Şəbəkənin broadcast IP ünvanıdır. Yəni 10.2.24.* aralığında olan bütün cihazlara mesaj göndəriləcək.

//var endPoint = new IPEndPoint(ip, 27001);
//// Mesajın göndəriləcəyi ünvan (broadcast IP) və port nömrəsini təyin edirik.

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
//// Göndəriləcək mesajların siyahısı. Bu nümunədə ASCII şəkil animasiyası kimi görünür.

//var i = 0;
//// İndeksi saxlamaq üçün sayğac.

//var length = messages.Count;
//// Siyahıdakı mesajların ümumi sayını alırıq.

//while (true)
//{
//    var data = Encoding.UTF8.GetBytes(messages[i++ % length]);
//    // Siyahıdakı növbəti mesajı UTF8 formatında bayt massivi şəklinə çeviririk.
//    // i++ % length — siyahının sonuna çatanda yenidən 0-a qayıdır (dairəvi animasiya üçün).

//    client.Send(data, data.Length, endPoint);
//    // Mesajı müəyyən edilmiş broadcast ünvanına (10.2.24.255:27001) göndəririk.

//    Thread.Sleep(100);
//    // Hər göndərmədən sonra 100 millisanə gecikmə yaradırıq (yəni saniyədə ~10 mesaj).
//}

#endregion

#region Listener
//var listener = new UdpClient(27001);
//// 27001 portunda UDP server (dinləyici) yaradırıq.
//// Yəni bu port üzərindən gələn bütün UDP mesajlarını qəbul edə biləcək.

//listener.EnableBroadcast = true;
//// Broadcast mesajlarını qəbul etməyə icazə veririk.
//// Əgər bu false olsaydı, "255"-lə bitən ünvanlardan gələn mesajları ala bilməzdik.

//var endpoint = new IPEndPoint(IPAddress.Any, 0);
//// Hər hansı IP-dən və istənilən portdan gələn mesajları qəbul etmək üçün endpoint yaradılır.
//// Yəni şəbəkədəki istənilən cihazdan gələn UDP məlumatı qəbul ediləcək.

//while (true)
//{
//    var receiveBuffer = listener.Receive(ref endpoint);
//    // UDP üzərindən gələn məlumatı qəbul edirik.
//    // Bu metod bloklayıcıdır (yəni yeni mesaj gələnə qədər gözləyir).

//    var message = Encoding.UTF8.GetString(receiveBuffer);
//    // Alınan bayt məlumatını UTF8 formatında oxunabilən string şəklinə çeviririk.

//    Console.WriteLine(message);
//    // Mesajı ekrana çap edirik.

//    Thread.Sleep(100);
//    // Kiçik gecikmə veririk ki, mesajlar oxunaqlı şəkildə görünsün.

//    Console.Clear();
//    // Konsolu təmizləyirik (animasiya effekti yaradır).
//}

#endregion
#endregion



/*

                                                                                                FTP (File Transfer Protocol)

FTP (File Transfer Protocol) - Bu, fayl transferi üçün istifadə olunan bir protokoldur. FTP vasitəsilə istifadəçilər faylları bir serverdən
digər serverə və ya öz kompüterlərinə yükləyə və ya endirə bilirlər. FTP protokolu əsasən iki rejimdə işləyir: aktiv və passiv.
Aktiv rejimdə, müştəri serverə qoşulur və server müştəriyə məlumat göndərir. Passiv rejimdə isə, müştəri serverə qoşulur və müştəri serverdən məlumat alır.

                                                                                                    FTP Example
*/

// İlk öncə internetdə bəzi saytlar varki bunlar bizə müəyyən müddətlik ftp serverlər təklif edir ki, biz orada fayllar yükləyə və endirə bilək. Məsələn, http://sftpcloud.io/ bu saytda biz qeydiyyatdan keçib pulsuz ftp server əldə edə bilərik. Və orada fayllar yükləyə və endirə bilərik.
// Və deprecated classlar yerinə FluentFtp nuget paketini yekləyirik.

using System.Net.Mail;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Search;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;




#region FTP

// FTP serverdə faylların siyahısını göstərir, sonra həmin faylları endirir
GetFTP();

// Endiriləcək fayl adlarının siyahısı
List<string> fileNames = [
    "Akif.txt",
    "Huseyn.txt",
    "Sufiye.txt",
    "Gulcin.txt",
    "Firidun.txt"
];

// Hər bir fayl üçün DownloadFTP funksiyasını çağırır (yəni hər faylı yükləyir)
fileNames.ForEach(DownloadFTP);


// ----------------------------------
// Serverdəki fayl siyahısını göstərən metod
// ----------------------------------
void GetFTP()
{
    //// FTP serverə sorğu yaradır (port 21 — standart FTP portudur)
    //var request = WebRequest.Create("ftp://eu-central-1.sftpcloud.io:21") as FtpWebRequest;

    //// Sorğunun növünü “faylların siyahısını al” olaraq təyin edir
    //request!.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

    //// Serverə giriş üçün istifadəçi adı və parolu təyin edir
    //request.Credentials =
    //    new NetworkCredential("e8218b59b8f348c89ca1c95fa5b46a07", "Uunjg2F4X6OPSjCA7xLfo210AtzbjfzM");

    //// Serverdən cavabı alır
    //var response = request.GetResponse() as FtpWebResponse;

    //// Serverin göndərdiyi məlumat axınını (stream) alır
    //var stream = response.GetResponseStream();

    //// Axını oxumaq üçün StreamReader obyektini yaradır
    //var reader = new StreamReader(stream);

    //// Serverdən gələn bütün məlumatı (fayl siyahısını) oxuyur
    //var data = reader.ReadToEnd();

    //// Məlumatı konsola çıxarır (yəni serverdəki faylları göstərir)
    //Console.WriteLine(data);
}


// ----------------------------------
// Serverə fayl yükləyən metod (hazırda çağırılmır)
// ----------------------------------
void UploadFTP()
{
    //// FTP serverdə yaradılacaq faylın yolunu göstərir
    //var request =
    //    WebRequest.Create("ftp://eu-central-1.sftpcloud.io:21/statusCodeList.png") as FtpWebRequest;

    //// Sorğunun növünü “fayl yüklə” olaraq təyin edir
    //request!.Method = WebRequestMethods.Ftp.UploadFile;

    //// Serverə giriş üçün istifadəçi adı və parol əlavə edir
    //request.Credentials =
    //    new NetworkCredential("e8218b59b8f348c89ca1c95fa5b46a07", "Uunjg2F4X6OPSjCA7xLfo210AtzbjfzM");

    //// Lokal kompüterdə yüklənəcək faylı açır
    //var fileStream =
    //    new FileStream(@"C:\Users\zamanov\Downloads\1619338681039.png", FileMode.Open);

    //// Serverə göndəriləcək məlumat axınını açır
    //var stream = request.GetRequestStream();

    //// Lokal fayldakı məlumatı serverə göndərir
    //fileStream.CopyTo(stream);

    //// Axınları bağlayır (resursları azad edir)
    //stream.Close();
    //fileStream.Close();
}


// ----------------------------------
// FTP serverdən fayl endirən metod
// ----------------------------------
void DownloadFTP(string fileName)
{
    //// FTP serverdə yüklənəcək faylın tam ünvanını yaradır
    //var request = WebRequest.Create($"ftp://eu-central-1.sftpcloud.io:21/{fileName}") as FtpWebRequest;

    //// Sorğunun növünü “fayl yüklə (download)” olaraq təyin edir
    //request!.Method = WebRequestMethods.Ftp.DownloadFile;

    //// Giriş məlumatlarını əlavə edir
    //request.Credentials =
    //    new NetworkCredential("e8218b59b8f348c89ca1c95fa5b46a07", "Uunjg2F4X6OPSjCA7xLfo210AtzbjfzM");

    //// Serverdən cavabı alır (fayl axını başlayır)
    //var response = request.GetResponse() as FtpWebResponse;

    //// Serverdən gələn məlumat axınını alır
    //var stream = response.GetResponseStream();

    //// Faylı lokal olaraq saxlayacağı qovluğu və fayl adını göstərir
    //var fileStream = new FileStream(@$"C:\Users\zamanov\Downloads\fromStudents\{fileName}", FileMode.Create);

    //// Serverdən gələn fayl məzmununu lokal diskinə yazır
    //stream.CopyTo(fileStream);

    //// Axınları bağlayır (resursları azad edir)
    //stream.Close();
    //fileStream.Close();
}
#endregion
/*
                                                                                             Mail Protocols

Mail protokolları - Elektron poçt xidmətlərinin işləməsi üçün istifadə olunan standart protokollardır. Əsasən 3 əsas mail protokolu mövcuddur: SMTP, POP3 və IMAP.
 
SMTP (Simple Mail Transfer Protocol) - Bu protokol elektron poçtların göndərilməsi üçün istifadə olunur. SMTP serverləri vasitəsilə istifadəçilər elektron poçtlarını digər istifadəçilərə göndərə bilirlər.
POP3 (Post Office Protocol version 3) - Bu protokol elektron poçtların alınması üçün istifadə olunur. POP3 serverləri vasitəsilə istifadəçilər elektron poçtlarını öz kompüterlərinə yükləyə bilirlər. POP3 protokolu sadədir və əsasən tək cihazdan istifadə edən istifadəçilər üçün uyğundur.
IMAP (Internet Message Access Protocol) - Bu protokol da elektron poçtların alınması üçün istifadə olunur, lakin POP3-dən fərqli olaraq IMAP istifadəçilərə elektron poçtlarını serverdə saxlamağa və müxtəlif cihazlardan eyni anda daxil olmağa imkan verir. IMAP protokolu daha mürəkkəbdir və əsasən çox cihazdan istifadə edən istifadəçilər üçün uyğundur.

İndi gəlin code example-a baxaq:
                                                                                                  SMTP Example

*/

#region SMTP


// ------------------------------------------
// Köhnə .NET SmtpClient ilə nümunə (artıq obsolete sayılır)
// ------------------------------------------
void SMTP() // SmtpClient from using System.Net.Mail is obsolete
{
    // Aşağıdakı sətirlər klassik üsulla e-poçt göndərmək üçündür,
    // amma .NET 6+ versiyasında SmtpClient köhnəlmiş sayılır, ona görə şərhə alınıb.

    //var client = new SmtpClient("smtp.gmail.com", 587); // Gmail SMTP serverinə qoşulmaq üçün
    //client.EnableSsl = true;                            // SSL (şifrələnmiş əlaqə) aktivləşdirilir

    //client.Credentials = new NetworkCredential("fbms.1223@gmail.com", "adfiauzxfgbrhssx"); // Gmail hesab məlumatı
    // Burada account iki hissəli doğrulama zamanı şifrə təhlükəsizliyi üçün accountun - tətbiq parolları hissəsində bir parol yaranır və o istifadə oluna bilir.

    //var message = new MailMessage
    //{
    //    Subject = "Test Mail Protocols",                // Mövzu hissəsi
    //    Body = "WINTER IS COMING!!! (WINTER = EXAM)"   // Mətn hissəsi
    //};

    //message.From = new MailAddress("fbms.1223@gmail.com", "Elon Musk"); // Göndərən şəxs

    // E-poçt göndəriləcək şəxslərin siyahısı
    //message.To.Add(new MailAddress("abbashaciyev313@gmail.com"));
    //message.To.Add(new MailAddress("hsbziyev@gmail.com"));
    //message.To.Add(new MailAddress("h.ibad.3008@gmail.com"));
    //message.To.Add(new MailAddress("g.hebillayeva46@gmail.com"));
    //message.To.Add(new MailAddress("yusifligulay06@gmail.com"));
    //message.To.Add(new MailAddress("sufiye.huseynzade.20@gmail.com"));
    //message.To.Add(new MailAddress("zamanov@itstep.org"));

    //client.Send(message); // Mesajı göndərir
}


// ------------------------------------------
// Müasir üsulla MailKit kitabxanası ilə SMTP nümunəsi
// ------------------------------------------
void SMTPMailKit()
{
    var client = new SmtpClient(); // MailKit SmtpClient obyektini yaradır
    client.Connect("smtp.gmail.com", 587);               // Gmail-in SMTP serverinə 587 portu ilə qoşulur (TLS)
    client.Authenticate("fbms.1223@gmail.com", "adfiauzxfgbrhssx"); // Gmail hesab məlumatı ilə login olur

    var message = new MimeMessage();                     // Yeni e-poçt mesajı yaradır
    message.From.Add(new MailboxAddress("Donald Trump", "fbms.1223@gmail.com")); // Göndərən şəxsin adı və ünvanı

    // Qəbul edən şəxslərin siyahısı (birdən çox şəxsə eyni anda göndərilir)
    message.To.AddRange(new[]
    {
        MailboxAddress.Parse("abbashaciyev313@gmail.com"),
        MailboxAddress.Parse("hsbziyev@gmail.com"),
        MailboxAddress.Parse("h.ibad.3008@gmail.com"),
        MailboxAddress.Parse("g.hebillayeva46@gmail.com"),
        MailboxAddress.Parse("yusifligulay06@gmail.com"),
        MailboxAddress.Parse("sufiye.huseynzade.20@gmail.com"),
        MailboxAddress.Parse("zamanov@itstep.org"),
    });

    message.Subject = "Exam";                            // E-poçt mövzusu (subject hissəsi)

    // Mətn hissəsi (plain text versiya - sadə mətn)
    //message.Body = new TextPart("plain")
    //{
    //    Text = "WINTER IS COMING!!! (WINTER = EXAM)"
    //};

    // HTML formatında bədən hissəsi (rəng, şəkil, link və s.)
    message.Body = new TextPart("html")
    {
        Text = """
        <h1 style='color:red;'>WINTER IS COMING!!! (WINTER = EXAM)</h1>
        <a href='https://pranx.com/hacker/'>Dont click</a>
        <img src='https://insights.ibx.com/wp-content/uploads/2019/06/first-aid-kit-screenshot.png'/>
        """
    };

    client.Send(message);                                // Mesajı göndərir
    client.Disconnect(true);                             // Serverlə əlaqəni kəsir (true = təhlükəsiz bağlanma)
}


// ------------------------------------------
// IMAP protokolu ilə e-poçtları oxuma və idarə etmə
// ------------------------------------------
void IMAP()
{
    var imapClient = new ImapClient();                   // MailKit IMAP müştərisini yaradır
    imapClient.Connect("imap.gmail.com", 993, true);     // Gmail-in IMAP serverinə SSL ilə 993 portundan qoşulur

    imapClient.Authenticate("fbms.1223@gmail.com", "adfiauzxfgbrhssx"); // İstifadəçi daxil olur

    var inbox = imapClient.Inbox;                        // “Inbox” qovluğuna daxil olur
    inbox.Open(FolderAccess.ReadWrite);                  // Qovluğu oxuma və dəyişmə rejimində açır

    var ids = inbox.Search(SearchQuery.All);             // Bütün mesajların ID-lərini alır

    // Bütün mesajların mətnlərini göstərmək istəsən, aşağıdakı sətirləri aç:
    //foreach (var id in ids)
    //{
    //    Console.WriteLine($"{id}. {inbox.GetMessage(id).TextBody}"); // Mesajın nömrəsini və mətnini göstərir
    //}

    //inbox.SetFlags(new UniqueId(120), MessageFlags.Deleted, true); // Xüsusi mesajı silinmiş kimi işarələyir
    //inbox.AddFlags(ids, MessageFlags.Seen, true);                   // Bütün mesajları "oxunmuş" kimi işarələyir
    inbox.AddFlags(ids, MessageFlags.Deleted, true);                 // Bütün mesajları "silinmiş" kimi işarələyir

    inbox.Expunge();                                  // Silinmiş kimi işarələnən mesajları serverdən həqiqətən silir
    inbox.Close();                                    // Qovluğu bağlayır
}


#endregion






/*










































































































 
 */