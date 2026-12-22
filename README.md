# Görsel Programlama Dersi Uygulamalarım

Görsel Programlama dersinde C# ve Windows Forms ile yaptığım haftalık uygulamalar. Her proje tek bir konuyu veya kontrolü ele alan küçük, bağımsız bir örnektir.

![C#](https://img.shields.io/badge/C%23-Windows%20Forms-512BD4)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022-5C2D91)

## İçindekiler

| Bölüm | Konu | Proje |
|---|---|:---:|
| [1. Temel kontroller ve olaylar](#1-temel-kontroller-ve-olaylar) | Mesaj kutuları, yerleşim, font, renk, klavye ve fare olayları | 28 |
| [2. Formlarla çalışma](#2-formlarla-çalışma-171126) | Form özellikleri, çoklu form, açılış formu | 8 |
| [3. Şekilli formlar, MDI ve TextBox](#3-şekilli-formlar-mdi-ve-textbox-241126) | Region, MDI, metin işlemleri, linkler | 11 |
| [4. CheckBox, RadioButton ve diyaloglar](#4-checkbox-radiobutton-ve-diyaloglar-11226) | Seçim kontrolleri, DialogResult, ToolTip | 6 |
| [5. Listeler ve taşıyıcı kontroller](#5-listeler-ve-taşıyıcı-kontroller-151226) | ListBox, ComboBox, Panel, TabControl | 16 |
| [6. Zamanlayıcı, tarih ve resim işlemleri](#6-zamanlayıcı-tarih-ve-resim-işlemleri-221226) | Timer, DateTimePicker, PictureBox, piksel işlemleri | 17 |
| [7. Sınav soruları](#7-sınav-soruları) | Sınav sorularının çözümleri | 5 |
| [8. C# temelleri](#8-c-temelleri) | Veri tipleri, dönüşümler, string işlemleri | Kod örnekleri |

## Kurulum ve çalıştırma

**Gerekenler**

- Windows
- Visual Studio 2022 ve **.NET desktop development** iş yükü
- .NET Framework 4.8 Developer Pack ve .NET 8 SDK

**Adımlar**

1. Repoyu klonlayın:

   ```bash
   git clone https://github.com/jesusamaisa/G-rsel_Programlama_Dersi_Uygulamalar-m.git
   ```

2. İlgili haftanın klasöründeki `.sln` dosyasını Visual Studio ile açın.
3. Solution Explorer'da çalıştırmak istediğiniz projeye sağ tıklayıp **Set as Startup Project** seçin.
4. `F5` ile çalıştırın.

Projelerin çoğu .NET Framework 4.8 hedefler. 1. bölümün ilk tablosundaki 12 proje .NET 8 kullanır ve bir solution'a bağlı değildir; bunları doğrudan `.csproj` dosyasından açın.

## Uygulamalar

### 1. Temel kontroller ve olaylar

Klasör: [`Muhammed İsa Erkan 221001019`](<Muhammed İsa Erkan 221001019>)

**Mesaj kutuları, yerleşim ve font (.NET 8)**

| Proje | Açıklama |
|---|---|
| [Mesaj Pencereleri](<Muhammed İsa Erkan 221001019/Mesaj Pencereleri>) | `MessageBox.Show` parametreleri ve `DialogResult` ile işlem yapma |
| [İnput Box](<Muhammed İsa Erkan 221001019/İnput Box>) | `Microsoft.VisualBasic` içindeki `InputBox` ile bilgi alma |
| [EnabledBaglanti](<Muhammed İsa Erkan 221001019/EnabledBaglanti>) | `Enabled` ile Bağlan / Bağlantıyı Kes düğmelerini yönetme |
| [VisibleAskerlik](<Muhammed İsa Erkan 221001019/VisibleAskerlik>) | Cinsiyet ve yaşa göre alanları `Visible` ile gösterme |
| [FontIslemleri](<Muhammed İsa Erkan 221001019/FontIslemleri>) | Kalın, eğik, altı ve üstü çizili yazı, boyut değiştirme |
| [FontAileleri](<Muhammed İsa Erkan 221001019/FontAileleri>) | Bilgisayardaki fontları `FontFamily` ile listeleme |
| [KonumBoyutAyari](<Muhammed İsa Erkan 221001019/KonumBoyutAyari>) | `Left`, `Top`, `Width`, `Height` değerlerini NumericUpDown ile değiştirme |
| [ButonHizalama](<Muhammed İsa Erkan 221001019/ButonHizalama>) | `SetBounds`, `Location` ve `Size` ile kontrolleri hizalama |
| [ScaleMetodu](<Muhammed İsa Erkan 221001019/ScaleMetodu>) | Formu ve kontrolleri seçilen oranda ölçekleme |
| [ZiplayanTop](<Muhammed İsa Erkan 221001019/ZiplayanTop>) | Timer ile form kenarlarından seken top |
| [AnchorOrnegi](<Muhammed İsa Erkan 221001019/AnchorOrnegi>) | Form boyutu değişince yerleşimi `Anchor` ile koruma |
| [DockOrnegi](<Muhammed İsa Erkan 221001019/DockOrnegi>) | `Dock` ayarları ve birden çok kontrolü tek olaya bağlama |

**Renk, klavye ve fare olayları (.NET Framework 4.8)**

| Proje | Açıklama |
|---|---|
| [U067_RenkIslemleri](<Muhammed İsa Erkan 221001019/U067_RenkIslemleri>) | `BackColor`, `ForeColor` ve `ColorDialog` |
| [U068_RgbRenkAyari](<Muhammed İsa Erkan 221001019/U068_RgbRenkAyari>) | `Color.FromArgb` ile RGB renk oluşturma |
| [U069_SaydamRenkler](<Muhammed İsa Erkan 221001019/U069_SaydamRenkler>) | Alpha değeriyle yarı saydam şekiller |
| [U070_TextAlign](<Muhammed İsa Erkan 221001019/U070_TextAlign>) | TextBox içindeki yazıyı hizalama |
| [U071_TextChangedHesap](<Muhammed İsa Erkan 221001019/U071_TextChangedHesap>) | `TextChanged` ile düğmesiz, anlık çarpma |
| [U072_TusKodlari](<Muhammed İsa Erkan 221001019/U072_TusKodlari>) | Basılan tuşun adını ve kodunu gösterme |
| [U073_KeyDownKisayollar](<Muhammed İsa Erkan 221001019/U073_KeyDownKisayollar>) | `KeyDown` ve `KeyPreview` ile kısayol tuşları |
| [U074_RakamYaziya](<Muhammed İsa Erkan 221001019/U074_RakamYaziya>) | `KeyPress` ile rakamları yazıya çevirme |
| [U075_FareRenkDegisimi](<Muhammed İsa Erkan 221001019/U075_FareRenkDegisimi>) | `MouseEnter`, `MouseLeave`, `MouseHover` ile renk değişimi |
| [U076_FareTakip](<Muhammed İsa Erkan 221001019/U076_FareTakip>) | `MouseMove` ile fareyi takip eden kontrol |
| [U077_FareTuslari](<Muhammed İsa Erkan 221001019/U077_FareTuslari>) | `e.Button` ile basılan fare düğmesini ayırt etme |
| [U078_FareElipsCizme](<Muhammed İsa Erkan 221001019/FareElipsCizme>) | Sol düğmeyle elips çizme, sağ düğmeyle silme |
| [U079_FareTekerlek](<Muhammed İsa Erkan 221001019/U079_FareTekerlek>) | `MouseWheel` ile form yüksekliğini değiştirme |
| [U080_EnterIleGecis](<Muhammed İsa Erkan 221001019/U080_EnterIleGecis>) | `SelectNextControl` ile Enter tuşuyla sonraki alana geçme |
| [U081_ValidatingKontrol](<Muhammed İsa Erkan 221001019/U081_ValidatingKontrol>) | Not, e-posta, plaka ve telefon girişini doğrulama |
| [U082_BeklemeImleci](<Muhammed İsa Erkan 221001019/U082_BeklemeImleci>) | Uzun işlemlerde bekleme imleci gösterme |

### 2. Formlarla çalışma (17.11.26)

Klasör: [`Görsel Programlama 17.11.26`](<Görsel Programlama 17.11.26>)

| Proje | Açıklama |
|---|---|
| [HelpButton](<Görsel Programlama 17.11.26/HelpButton>) | `HelpRequested` ve `Help.ShowPopup` ile yardım balonu |
| [FormOzellikleri](<Görsel Programlama 17.11.26/FormOzellikleri>) | Form özelliklerini çalışma anında değiştirme |
| [DinamikButon](<Görsel Programlama 17.11.26/DinamikButon>) | `Controls.Add` ve `Remove` ile dinamik düğmeler |
| [CozunurlukOlcekleme](<Görsel Programlama 17.11.26/CozunurlukOlcekleme>) | Formu ekran çözünürlüğüne göre ölçekleme |
| [IkinciFormAcma](<Görsel Programlama 17.11.26/IkinciFormAcma>) | `Show` / `ShowDialog` farkı ve formun tekrar açılmasını önleme |
| [FormlarArasiErisim](<Görsel Programlama 17.11.26/FormlarArasiErisim>) | Başka bir formdaki değişken ve kontrole erişme |
| [AcilisFormu](<Görsel Programlama 17.11.26/AcilisFormu>) | 5 saniye sonra kapanan açılış ekranı (splash screen) |
| [SekilliForm](<Görsel Programlama 17.11.26/SekilliForm>) | `TransparencyKey` ve zemin resmiyle şekilli form |

### 3. Şekilli formlar, MDI ve TextBox (24.11.26)

Klasör: [`Muhammed İsa Erkan 221001019 24.11.26`](<Muhammed İsa Erkan 221001019 24.11.26>)

| Proje | Açıklama |
|---|---|
| [SekilliFormRegion](<Muhammed İsa Erkan 221001019 24.11.26/SekilliFormRegion>) | `GraphicsPath` ve `Region` ile şekilli form |
| [SekilliButon](<Muhammed İsa Erkan 221001019 24.11.26/SekilliButon>) | Yuvarlak düğmeler |
| [MdiForm](<Muhammed İsa Erkan 221001019 24.11.26/MdiForm>) | MDI ana form, child formlar ve `LayoutMdi` ile döşeme |
| [SifreGirisi](<Muhammed İsa Erkan 221001019 24.11.26/SifreGirisi>) | `PasswordChar` ile 3 deneme hakkı olan şifre girişi |
| [ReadOnlySifre](<Muhammed İsa Erkan 221001019 24.11.26/ReadOnlySifre>) | Doğru şifreyle açılan `ReadOnly` alanlar |
| [KayitDatUndo](<Muhammed İsa Erkan 221001019 24.11.26/KayitDatUndo>) | Dosyaya kaydetme, `Modified` kontrolü ve `Undo` |
| [CokSatirliTextBox](<Muhammed İsa Erkan 221001019 24.11.26/CokSatirliTextBox>) | Çok satırlı TextBox ve `Lines` dizisi |
| [SeciliBolge](<Muhammed İsa Erkan 221001019 24.11.26/SeciliBolge>) | Seçili metni dönüştürme, arama ve silme |
| [LabelKisayol](<Muhammed İsa Erkan 221001019 24.11.26/LabelKisayol>) | `&` karakteriyle Alt kısayolları |
| [LinkLabel](<Muhammed İsa Erkan 221001019 24.11.26/LinkLabel>) | Web, e-posta, program ve klasör bağlantıları |
| [AcceptCancelButton](<Muhammed İsa Erkan 221001019 24.11.26/AcceptCancelButton>) | Enter ve Esc tuşlarını düğmelere bağlama |

### 4. CheckBox, RadioButton ve diyaloglar (1.12.26)

Klasör: [`Muhammed İsa Erkan 1.12.2026`](<Muhammed İsa Erkan 1.12.2026>)

| Proje | Açıklama |
|---|---|
| [DialogResultForm](<Muhammed İsa Erkan 1.12.2026/DialogResultForm>) | Kapanışta Evet / Hayır / İptal sonucuna göre kaydetme |
| [ToolTip](<Muhammed İsa Erkan 1.12.2026/ToolTip>) | `SetToolTip` ile açıklama balonları |
| [MalzemeKdvHesabi](<Muhammed İsa Erkan 1.12.2026/MalzemeKdvHesabi>) | KDV ve bayi indirimiyle tutar hesaplama |
| [CheckBoxOzellikleri](<Muhammed İsa Erkan 1.12.2026/CheckBoxOzellikleri>) | `Appearance`, `ThreeState`, `CheckState`, `AutoCheck` |
| [RadioButtonGruplari](<Muhammed İsa Erkan 1.12.2026/RadioButtonGruplari>) | GroupBox ile bağımsız seçim grupları |
| [RadioHizalama](<Muhammed İsa Erkan 1.12.2026/RadioHizalama>) | RadioButton ile yazı hizalama |

### 5. Listeler ve taşıyıcı kontroller (15.12.26)

Klasör: [`Muhammed İsa Erkan 221001019 15.12.26`](<Muhammed İsa Erkan 221001019 15.12.26>)

| Proje | Açıklama |
|---|---|
| [GroupBoxAskerlik](<Muhammed İsa Erkan 221001019 15.12.26/GroupBoxAskerlik>) | GroupBox ile kontrolleri topluca gizleme |
| [PanelKaydirma](<Muhammed İsa Erkan 221001019 15.12.26/PanelKaydirma>) | `AutoScroll` ile büyük resmi kaydırma |
| [TabControl](<Muhammed İsa Erkan 221001019 15.12.26/TabControl>) | Sekmeler, sekme resimleri ve `Alignment` |
| [ListBoxMetotlari](<Muhammed İsa Erkan 221001019 15.12.26/ListBoxMetotlari>) | Ekleme, silme, arama ve sayma metotları |
| [ListBoxTiklananSil](<Muhammed İsa Erkan 221001019 15.12.26/ListBoxTiklananSil>) | Tıklanan elemanı `RemoveAt` ile silme |
| [ListeBirlestirme](<Muhammed İsa Erkan 221001019 15.12.26/ListeBirlestirme>) | `Items.CopyTo` ile iki listeyi birleştirme |
| [OgrenciListeleri](<Muhammed İsa Erkan 221001019 15.12.26/OgrenciListeleri>) | Birbirine bağlı listeler ve dosyaya kayıt |
| [FindStringExact](<Muhammed İsa Erkan 221001019 15.12.26/FindStringExact>) | Listede kaldığı yerden devam eden arama |
| [PersonelKayit](<Muhammed İsa Erkan 221001019 15.12.26/PersonelKayit>) | Ekleme, silme, bulma ve değiştirme içeren personel kaydı |
| [CokSecimliListe](<Muhammed İsa Erkan 221001019 15.12.26/CokSecimliListe>) | Çoklu seçim ve listeler arası aktarma |
| [SiraliListe](<Muhammed İsa Erkan 221001019 15.12.26/SiraliListe>) | `Sorted` ile alfabetik liste |
| [KabarcikSiralamaListe](<Muhammed İsa Erkan 221001019 15.12.26/KabarcikSiralamaListe>) | Kabarcık sıralama ve `BeginUpdate` / `EndUpdate` süre karşılaştırması |
| [CheckedListBox](<Muhammed İsa Erkan 221001019 15.12.26/CheckedListBox>) | İşaretlenen malzemelerin toplam fiyatı |
| [ComboBoxFont](<Muhammed İsa Erkan 221001019 15.12.26/ComboBoxFont>) | Yazı tipi ve boyutu seçme |
| [ComboBoxRenkler](<Muhammed İsa Erkan 221001019 15.12.26/ComboBoxRenkler>) | `DrawItem` ile renkli ComboBox elemanları |
| [ComboBoxNesne](<Muhammed İsa Erkan 221001019 15.12.26/ComboBoxNesne>) | ComboBox içinde sınıf nesneleri ve `ToString` override |

### 6. Zamanlayıcı, tarih ve resim işlemleri (22.12.26)

Klasör: [`Muhammed İsa Erkan 221001019 22.12.26`](<Muhammed İsa Erkan 221001019 22.12.26>)

| Proje | Açıklama |
|---|---|
| [NumericUpDown](<Muhammed İsa Erkan 221001019 22.12.26/NumericUpDown>) | Sınır, artış ve biçim ayarları |
| [DomainUpDown](<Muhammed İsa Erkan 221001019 22.12.26/DomainUpDown>) | Listeden renk seçme ve `Wrap` |
| [TrackBarResim](<Muhammed İsa Erkan 221001019 22.12.26/TrackBarResim>) | TrackBar ile resmi 0.25x - 4x ölçekleme |
| [ProgressBar](<Muhammed İsa Erkan 221001019 22.12.26/ProgressBar>) | Sıralama işleminin ilerlemesini gösterme |
| [TimerKayanBaslik](<Muhammed İsa Erkan 221001019 22.12.26/TimerKayanBaslik>) | Form başlığında kayan yazı |
| [TimerRenkDegisimi](<Muhammed İsa Erkan 221001019 22.12.26/TimerRenkDegisimi>) | 100 ms aralıkla yanıp sönme efekti |
| [SleepGecikme](<Muhammed İsa Erkan 221001019 22.12.26/SleepGecikme>) | `Thread.Sleep` ile gecikme ve arayüze etkisi |
| [DateTimePicker](<Muhammed İsa Erkan 221001019 22.12.26/DateTimePicker>) | Tarih tutarlılığını denetleyen öğrenci kaydı |
| [MonthCalendar](<Muhammed İsa Erkan 221001019 22.12.26/MonthCalendar>) | Takvimden tarih aralığı seçme |
| [Splitter](<Muhammed İsa Erkan 221001019 22.12.26/Splitter>) | Kontrolleri fareyle yeniden boyutlandırma |
| [ImageList](<Muhammed İsa Erkan 221001019 22.12.26/ImageList>) | Resim listesini PictureBox ve düğmelerde kullanma |
| [ResimParcalama](<Muhammed İsa Erkan 221001019 22.12.26/ResimParcalama>) | `AddStrip` ile resmi karelere ayırıp canlandırma |
| [PictureBoxResim](<Muhammed İsa Erkan 221001019 22.12.26/PictureBoxResim>) | Dosyadan veya panodan resim yükleme, `SizeMode` |
| [ResimSecme](<Muhammed İsa Erkan 221001019 22.12.26/ResimSecme>) | Fareyle alan seçme, kırpma ve döndürme |
| [PikselIslemleri](<Muhammed İsa Erkan 221001019 22.12.26/PikselIslemleri>) | `GetPixel` / `SetPixel` ile negatif ve emboss efekti |
| [ResimDondurme](<Muhammed İsa Erkan 221001019 22.12.26/ResimDondurme>) | `Clone` ve `RotateFlip` ile döndürme |
| [ResimOzellikleri](<Muhammed İsa Erkan 221001019 22.12.26/ResimOzellikleri>) | Boyut, piksel formatı, çözünürlük ve frame sayısı |

### 7. Sınav soruları

Klasör: [`Görsel Programlama Deneme`](<Görsel Programlama Deneme>) · Sorular: [`Sınavdaki sorular.txt`](<Sınavdaki sorular.txt>)

| Proje | Açıklama |
|---|---|
| [S1_ListBoxArama](<Görsel Programlama Deneme/S1_ListBoxArama>) | Girilen metni ListBox'ta arama ve eşleşenleri seçme |
| [S2_SurukleBirak](<Görsel Programlama Deneme/S2_SurukleBirak>) | İki ListBox arasında sürükle-bırak |
| [S3_ScrollBarRenk](<Görsel Programlama Deneme/S3_ScrollBarRenk>) | ScrollBar ile panelin zemin veya yazı rengini ayarlama |
| [S4_UrunListesi](<Görsel Programlama Deneme/S4_UrunListesi>) | Giriş kontrollü ürün listesi ve toplam tutar |
| [S5_ButonHareket](<Görsel Programlama Deneme/S5_ButonHareket>) | Düğmeyi (0,0) - (250,250) sınırları içinde hareket ettirme |

### 8. C# temelleri

Klasör: [`Programlama Dilinin Yapısı`](<Programlama Dilinin Yapısı>)

Değişkenler ve veri tipleri, sınır aşımı (`checked` / `unchecked`), yuvarlama ve sayı biçimlendirme, `Parse` / `TryParse`, taban dönüşümleri, string karşılaştırma, `Trim`, `Substring` ve `Split` örnekleri. Bu klasör proje dosyası içermez; kodlar inceleme amaçlıdır.

## Repo yapısı

- Her proje klasöründe konuyu kısaca anlatan ayrı bir `README.md` bulunur (sınav soruları hariç).
- Ana dizindeki proje klasörleri (`AcilisFormu`, `MdiForm` vb.) 17.11 ve 24.11 haftalarının kopyalarıdır. Güncel yapı için haftalık klasörleri kullanın.
- `Bilgisayar Görmesi` ve `ConsoleApp1` klasörleri ilk haftalardaki deneme dosyalarını içerir.

## Geliştirici

**Muhammed İsa Erkan** · [@jesusamaisa](https://github.com/jesusamaisa)
