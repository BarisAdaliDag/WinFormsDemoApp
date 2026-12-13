# C# Windows Forms Dersleri

C# ile Windows Forms (WinForms) öğrenirken yazdığım örnekler ve ders notları.

**Takip ettiğim seri:** [C# Windows Forms Tutorial for Beginners – CodeWithSalar (YouTube playlist)](https://www.youtube.com/playlist?list=PLbDsRCGLbN1_-ZWS6G5ionKox0Ahrdv_H)

## Projeler

| Proje | Video | Konu |
|---|---|---|
| [WinFormsDemo](WinFormsDemo) | [5. Button Control](https://www.youtube.com/watch?v=r6cRRNkDbKc) | Buton ekleme, isimlendirme, `Text` ve `Enabled` |
| [06-CreateEvents](06-CreateEvents) | [6. Create Events](https://www.youtube.com/watch?v=l-WAafU2Q5w) | Butona `Click` event'i bağlama |
| [07-DeleteEvents](07-DeleteEvents) | [7. Delete Events](https://www.youtube.com/watch?v=1SiYBMOYxbw) | Event silme ve event adını düzeltme |
| [08-FormLoadEvent](08-FormLoadEvent) | [8. Form Load Event](https://www.youtube.com/watch?v=31ssR8HPdXE) | Form açılırken başlangıç ayarı yapma |
| [09-ToString](09-ToString) | [9. ToString()](https://www.youtube.com/watch?v=bJUcjFtGehk) | Sayıyı yazıya çevirip formda gösterme |
| [10-LabelControl](10-LabelControl) | [10. Label Control](https://www.youtube.com/watch?v=uwNgG0iWxEs) | Formda bilgi, sonuç ve hata mesajı gösterme |
| [11-TextboxControl](11-TextboxControl) | [11. Textbox Control](https://www.youtube.com/watch?v=wCqze14g2ak) | Kullanıcıdan bilgi alma, boş alan kontrolü |
| [12-SimpleCalculator](12-SimpleCalculator) | [12. Simple Calculator](https://www.youtube.com/watch?v=9qLF_iv780M) | Dört işlem yapan hesap makinesi |
| [13-RadioButton](13-RadioButton) | [13. Radio Button Control](https://www.youtube.com/watch?v=IricCey_QeU) | Seçeneklerden sadece birini seçtirme |
| [14-Checkbox](14-Checkbox) | [14. Checkbox Control](https://www.youtube.com/watch?v=XGpk10x0WfE) | Birden fazla seçenek işaretletme, sipariş özeti |
| [15-ComboBox](15-ComboBox) | [15. ComboBox Control](https://www.youtube.com/watch?v=Usuw1xrZ2jw) | Açılır listeden seçim yaptırma |
| [16-GroupBox](16-GroupBox) | [16. GroupBox Control](https://www.youtube.com/watch?v=GYsKI2in9dI) | Kontrolleri gruplama, grubu topluca açıp kapatma |
| [17-Panel](17-Panel) | [17. Panel Control](https://www.youtube.com/watch?v=rViMTC_vbnU) | Kontrolleri başlıksız bir alanda gruplama |
| [18-TabControl](18-TabControl) | [18. TabControl](https://www.youtube.com/watch?v=9VJVWQr_Zp0) | Tek formda sekmeler, koddan sekme değiştirme |
| [19-ListBox](19-ListBox) | [19. ListBox Control](https://www.youtube.com/watch?v=xDRn-qwCDpw) | Listeye isim ekleme, seçme, silme, temizleme |
| [20-ListBoxDataSource](20-ListBoxDataSource) | [20. ListBox with DataSource](https://www.youtube.com/watch?v=7vS4UGcO9OA) | Listeyi bir koleksiyona bağlama |
| [21-NameListApp](21-NameListApp) | [21. Name List App with ListBox](https://www.youtube.com/watch?v=cuMNG2pIT0Y) | İsim listesi uygulaması, cinsiyete göre filtreleme |
| [22-ListView](22-ListView) | [22. ListView Control](https://www.youtube.com/watch?v=UmXRcuvDs0Y) | Sütunlu liste, satır ekleme, okuma, silme |
| [23-MenuStrip](23-MenuStrip) | [23. MenuStrip](https://www.youtube.com/watch?v=c0AKsOGC3Z8) | Menü ve alt menü oluşturma |
| [24-MessageBox](24-MessageBox) | [24. MessageBox.Show()](https://www.youtube.com/watch?v=IBr2g_YxRm4) | Mesaj penceresi: başlık, buton ve ikon seçme |
| [25-MessageBoxResponse](25-MessageBoxResponse) | [25. MessageBox with User Response](https://www.youtube.com/watch?v=vmSxnYrUNL8) | Kullanıcının hangi butona bastığını okuma |
| [26-GroceryListApp](26-GroceryListApp) | [26. Build a Grocery List App](https://www.youtube.com/watch?v=pEF1-SMC_nM) | Alışveriş listesi uygulaması, onay pencereleri |
| [27-MultipleForms](27-MultipleForms) | [27. Multiple Forms](https://www.youtube.com/watch?v=rf7X05ufPPA) | Birden fazla form, Show ve ShowDialog farkı |

İlk dört video giriş konuları olduğu için ayrı projeleri yok, notları aşağıda.

## Çalıştırma

Gerekenler: Windows ve .NET 10 SDK.

Visual Studio'da `WinFormsDemoApp.slnx` dosyasını aç, istediğin projeye sağ tıkla, **Set as Startup Project** seç ve **F5**'e bas.

Komut satırından:

```powershell
dotnet run --project 06-CreateEvents
```

## Ders notları

### 1. WinForms nedir? ([video](https://www.youtube.com/watch?v=03YGv7Myb3o))

- Windows için masaüstü uygulaması yapmaya yarayan, Microsoft'un .NET arayüz kütüphanesidir.
- **Olay güdümlüdür (event-driven):** Kullanıcı bir şey yapar, event tetiklenir, ona bağlı kod çalışır.
- Yapısı: **form** (pencere) → **kontroller** (buton, label, textbox...) → **event'ler** → **C# kodu**.

### 2. Proje oluşturma ([video](https://www.youtube.com/watch?v=T6nzJwoouQE))

- Visual Studio'da **Create a new project → Windows Forms App** seçilir.
- Adında **(.NET Framework)** yazan şablon eski sürüm içindir, o seçilmez.
- **Solution**, projeleri bir arada tutan kaptır. Bir solution içinde birden fazla proje olabilir.

### 3. Visual Studio pencereleri ([video](https://www.youtube.com/watch?v=E2zLwFN4_f0))

| Pencere | Ne işe yarar |
|---|---|
| Solution Explorer | Proje dosyalarını gösterir |
| Toolbox | Forma eklenecek kontrolleri içerir |
| Properties | Seçili kontrolün özelliklerini değiştirir |
| Error List | Hataları listeler |

Kapanan pencere **View** menüsünden geri açılır. Raptiye simgesi pencereyi sabitler veya gizler.

### 4. Form kontrolü ([video](https://www.youtube.com/watch?v=SlhgXX4m0JI))

- `Form1.cs`: Kendi kodumuzu yazdığımız dosya.
- `Form1.Designer.cs`: Visual Studio'nun ürettiği kod. Genelde elle değiştirilmez.
- `InitializeComponent()`: Tasarımda eklenen kontrolleri oluşturan metot. Constructor içinde çağrılır, tanımı Designer dosyasındadır.

| Özellik | Görevi |
|---|---|
| `Text` | Pencere başlığı |
| `StartPosition` | Pencerenin açılacağı yer (`CenterScreen` = ekranın ortası) |
| `Name` | Formun koddaki adı |

### 5. Button kontrolü ([video](https://www.youtube.com/watch?v=r6cRRNkDbKc))

- Buton, Toolbox'tan sürükleyerek veya çift tıklayarak eklenir.
- **İsimlendirme:** ön ek + görev. Örnek: `btnSave`, `btnCancel`.

| Özellik | Görevi |
|---|---|
| `Name` | Butonun koddaki adı |
| `Text` | Butonun üstünde görünen yazı |
| `Enabled` | `false` ise buton tıklanamaz |

Özellikler Properties penceresinden veya koddan ayarlanabilir. Başlangıç ayarları için uygun yer constructor'dır, `InitializeComponent()` satırından sonra yazılır:

```csharp
public Form1()
{
    InitializeComponent();
    btnShowHelp.Text = "Show Help";
    btnShowHelp.Enabled = false;
}
```

### 6. Event oluşturma ([video](https://www.youtube.com/watch?v=l-WAafU2Q5w))

Event, bir şeyin olduğunu bildiren sinyaldir (tıklama, tuşa basma, formun yüklenmesi gibi).

**Event bağlamanın yolları:**

1. **Properties penceresi (önerilen):** Butonu seç, şimşek simgesine geç, `Click` yanına çift tıkla.
2. **Kendi adını vermek:** Aynı yere metot adını yazıp Enter'a bas.
3. **Hızlı yol:** Tasarımda kontrole çift tıkla. Sadece varsayılan event'i bağlar.

| Kontrol | Varsayılan event |
|---|---|
| Button | `Click` |
| TextBox | `TextChanged` |
| Form | `Load` |

```csharp
private void btnPlay_Click(object sender, EventArgs e)
{
    button1.Enabled = true;
}
```

- `sender`: Event'i tetikleyen kontrol.
- `e`: Event hakkında ek bilgi.
- Önce butonun adını değiştir, sonra event ekle. Metot adı butonun adından üretilir.
- Event metodunu sadece `Form1.cs` içinden silmek hata verir, çünkü Designer dosyası hâlâ o metoda bağlıdır.

### 7. Event silme ([video](https://www.youtube.com/watch?v=1SiYBMOYxbw))

Bir event iki yerde durur: metot `Form1.cs` içinde, bağlantısı (event handler) `Form1.Designer.cs` içinde. Bu yüzden iki adımda silinir:

1. `Form1.cs` içinden event metodunu sil.
2. `Form1.Designer.cs` içinden ona bağlı satırı sil:

```csharp
btnHello.Click += btnHello_Click;
```

İkinci adım unutulursa proje derlenmez ve tasarım ekranı açılmaz:

```text
CS0103: The name 'btnHello_Click' does not exist in the current context
```

Hata ekranındaki linke tıklamak doğrudan silinecek satıra götürür. Tasarım ekranı geri gelmezse kapatıp `Form1.cs` dosyasına çift tıkla.

**Event adını düzeltme:** Butonun adını sonradan değiştirmek event metodunun adını değiştirmez. Örneğin `button2` için oluşan `button2_Click`, buton `BtnOpen` yapılsa da aynı kalır. İki çözüm var:

- Event'i silip yeniden oluşturmak.
- Metodun adını `Form1.cs` içinde, bağlantısını da `Form1.Designer.cs` içinde aynı isimle değiştirmek:

```csharp
BtnOpen.Click += btnOpen_Click;
```

`MessageBox.Show("Hello");` ekrana küçük bir mesaj penceresi açar.

### 8. Form Load event'i ([video](https://www.youtube.com/watch?v=31ssR8HPdXE))

- `Load`, form açılırken **kendiliğinden** çalışır. Kullanıcının bir şey yapması gerekmez.
- Kontroller oluşturulduktan sonra, form ekranda görünmeden hemen önce tetiklenir.
- Form açılışında **bir kez** çalışır.
- Kullanım yeri: değişkenlere ilk değer vermek, kontrollerin başlangıç durumunu ayarlamak.
- `Load`, formun varsayılan event'idir. Eklemek için tasarımda formun boş bir yerine çift tıklamak yeterlidir.

Videodaki örnekte butonlar form açılırken kapatılır, Play'e basınca açılır:

```csharp
private void Form1_Load(object sender, EventArgs e)
{
    btnClose.Enabled = false;
    btnNewRound.Enabled = false;
    btnPlayAgain.Enabled = false;
}

private void btnPlay_Click(object sender, EventArgs e)
{
    btnClose.Enabled = true;
    btnNewRound.Enabled = true;
    btnPlayAgain.Enabled = true;
}
```

`Load`'un kendiliğinden çalıştığını görmek için `Form1_Load` içine geçici olarak `MessageBox.Show("Welcome to my application");` yazılabilir. Mesaj, form görünmeden önce çıkar.

### 9. ToString() metodu ([video](https://www.youtube.com/watch?v=bJUcjFtGehk))

Kontrollerin `Text` özelliği `string` tipindedir. Sayı gibi başka tipte bir değer doğrudan atanamaz:

```csharp
btnPlayAgain.Text = 10;   // Hata
```

```text
CS0029: Cannot implicitly convert type 'int' to 'string'
```

Çözüm, değeri `ToString()` ile yazıya çevirmektir:

```csharp
private void btnPlay_Click(object sender, EventArgs e)
{
    btnPlayAgain.Text = (2 + 2).ToString();   // "4"
    btnNewRound.Text = (3 + 3).ToString();    // "6"
    btnClose.Text = (4 + 4).ToString();       // "8"
}
```

- `int`, `double`, `bool` gibi tiplerin hepsinde kullanılır.
- Parantez önemlidir: önce işlem yapılır, sonra **sonuç** yazıya çevrilir. `2 + 2.ToString()` yazılırsa sonuç `"4"` değil `"22"` olur.
- Değer zaten `string` ise `ToString()` gerekmez.

### 10. Label kontrolü ([video](https://www.youtube.com/watch?v=uwNgG0iWxEs))

Label, formda yazı göstermek için kullanılır: kullanıcıya açıklama yapmak, sonuç veya hata göstermek gibi. İsim ön eki `lbl`: `lblName`, `lblAge`.

| Özellik | Görevi |
|---|---|
| `Text` | Görünen yazı |
| `AutoSize` | `true` ise boyut yazıya göre ayarlanır. Elle boyutlandırmak için `false` yapılır |
| `BorderStyle` | Kenarlık. `FixedSingle` ince çizgi ekler |
| `TextAlign` | Yazının label içindeki yeri (`MiddleCenter` = tam orta) |
| `BackColor` | Arka plan rengi |
| `Visible` | `false` ise kontrol görünmez |

Başlangıç yazıları `Form1_Load` içinde verilir, butona basınca değişkenlerdeki bilgiler eklenir:

```csharp
string name = "Salar";
int age = 40;

lblName.Text = "Name: " + name;
lblAge.Text = "Age: " + age;
```

`age` bir `int` olduğu halde burada `ToString()` gerekmez. `"yazı" + sayı` işleminde C# sayıyı kendisi yazıya çevirir. Ama `lblAge.Text = age;` hata verir (bkz. 9. ders).

**Gizli hata mesajı:** `lblError` tasarımda `Visible = false` yapılır, gerektiğinde koddan gösterilir:

```csharp
lblError.Visible = true;
```

Örnekte gerçek bir hata kontrolü yok. Mesaj, `Visible` özelliğini göstermek için her tıklamada çıkar.

### 11. Textbox kontrolü ([video](https://www.youtube.com/watch?v=wCqze14g2ak))

Textbox, kullanıcıdan bilgi almak için kullanılır. Label sadece gösterir, textbox'a yazı yazılabilir. İsim ön eki `tbx`: `tbxName`, `tbxAge`.

| Özellik | Görevi |
|---|---|
| `Text` | Kutunun içindeki yazı. Kullanıcının yazdığı buradan okunur |
| `PlaceholderText` | Kutu boşken görünen ipucu |
| `MaxLength` | Yazılabilecek en fazla karakter sayısı |
| `ReadOnly` | `true` ise içerik değiştirilemez |
| `Multiline` | `true` ise birden fazla satır yazılabilir |
| `PasswordChar` | Yazılanların yerine gösterilecek karakter, örneğin `*`. Sadece gizler, şifrelemez |
| `TextAlign` | Yazının hizası (sol, orta, sağ) |

Örnek uygulama üç adımdan oluşur:

**1. Oku:** Yazılanlar `Text` ile alınır ve her zaman `string` gelir.

```csharp
string name = tbxName.Text;
```

**2. Kontrol et:** `string.IsNullOrEmpty(name)` kutu boşsa `true` döner. Başındaki `!` sonucu tersine çevirir, `&&` ise bütün koşulların sağlanmasını ister. Yani `if` bloğu sadece bütün kutular doluysa çalışır.

```csharp
if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(age))
```

**3. Göster:** Bilgiler label'a yazılır ve label görünür yapılır. Boş alan varsa mesaj kutusu çıkar.

```csharp
lblSubmittedInformation.Text = $"{name}\n{age}";
lblSubmittedInformation.Visible = true;
```

- `$"..."` yazının içine `{değişken}` koymayı sağlar.
- `\n` alt satıra geçer.
- Şifre ekrana açık yazılmaz, yerine sabit `******` konur.

**Örneğin eksikleri:** `IsNullOrEmpty` sadece boşluk karakteri yazılmasını yakalamaz, onun için `string.IsNullOrWhiteSpace` kullanılır. Yaşın sayı olup olmadığı da kontrol edilmiyor. Şifre kutusunda `PasswordChar` denenip kaldırıldığı için şifre yazılırken görünür.

### 12. Basit hesap makinesi ([video](https://www.youtube.com/watch?v=9qLF_iv780M))

Önceki konuları birleştiren küçük bir proje. Kullanıcı iki sayı ve bir işlem işareti yazar, sonuç label'da çıkar.

**Formda yeni olan:** Başlık label'ında `Dock = Top` kullanılır. Label formun üst kenarına yapışır ve form genişleyince o da genişler.

**1. Yazıyı sayıya çevir:** Textbox'tan gelen değer `string` olduğu için hesap yapmadan önce çevrilir.

```csharp
double number1 = 0;
bool ok1 = double.TryParse(tbxNumber1.Text, out number1);
```

| Metot | Yazı sayı değilse |
|---|---|
| `double.Parse` | Exception fırlatır, program durabilir |
| `double.TryParse` | `false` döner, program çalışmaya devam eder |

`out number1`, çevrilen sayının `number1` değişkenine yazılacağını belirtir.

**2. Hatalıysa dur:** `!ok1 || !ok2`, "biri bile çevrilemediyse" demektir. `return` metodu orada bitirir.

```csharp
if (!ok1 || !ok2)
{
    MessageBox.Show("Incorrect number provided");
    return;
}
```

**3. İşlemi seç:** `switch`, yazılan işarete göre ilgili `case` bloğunu çalıştırır. Hiçbiri uymazsa `default` çalışır.

```csharp
switch (ope)
{
    case "+":
        lblResult.Text = (number1 + number2).ToString();
        break;
    default:
        lblResult.Text = "Unknown operator!";
        break;
}
```

**4. Sıfıra bölmeyi engelle:** Bölmeden önce `number2 != 0` kontrol edilir. `double` ile sıfıra bölmek program hatası vermez, sonuç sonsuz (∞) veya `NaN` olur. Kontrol, kullanıcıya anlamlı bir mesaj göstermek içindir.

**Dikkat edilecekler:**

- Ondalık ayırıcı Windows bölge ayarına bağlıdır. İngilizce (ABD) ayarında `2.5` yazılmalıdır; `2,5` yazılırsa virgül yok sayılır ve değer `25` olur. Türkçe ayarda ise ondalık için virgül kullanılır.
- İşlem kutusu boş bırakılırsa uyarı çıkmaz, sonuç değişmeden kalır.

### 13. RadioButton kontrolü ([video](https://www.youtube.com/watch?v=IricCey_QeU))

Kullanıcıya birkaç seçenekten **sadece birini** seçtirmek için kullanılır. Videoda isim ön eki `radio`: `radioVisa`, `radioCash`.

Aynı kapsayıcının (container) içindeki radio button'lar birbirine otomatik bağlıdır: biri seçilince diğerinin seçimi kalkar. Buradaki kapsayıcı formun kendisidir.

| Özellik | Görevi |
|---|---|
| `Text` | Seçeneğin yazısı |
| `Checked` | Seçiliyse `true`, değilse `false` |

**Tek event, birden fazla kontrol:** Varsayılan event `CheckedChanged`'dir. Üç butona ayrı ayrı event yazmak yerine aynısı bağlanır:

1. Tasarımda Ctrl'ye basılı tutarak bütün radio button'ları seç.
2. Properties'te şimşek simgesine geç.
3. `CheckedChanged` yanına metot adını yazıp Enter'a bas.

Metotta hangisinin seçili olduğuna `Checked` ile bakılır:

```csharp
private void RadioButtonSelection_CheckedChanged(object sender, EventArgs e)
{
    if (radioVisa.Checked)
    {
        lblSelection.Text = radioVisa.Text;
    }
    else if (radioCash.Checked)
    {
        lblSelection.Text = radioCash.Text;
    }
    else if (radioPayPal.Checked)
    {
        lblSelection.Text = radioPayPal.Text;
    }
}
```

`CheckedChanged` hem seçilince hem seçim kalkınca çalışır. Bu yüzden bir seçimden diğerine geçerken iki kez tetiklenir: biri kapanan, biri açılan buton için.

**Başlangıçta seçili olan:** Constructor içinde `InitializeComponent()` satırından sonra ayarlanır:

```csharp
radioPayPal.Checked = true;
```

### 14. CheckBox kontrolü ([video](https://www.youtube.com/watch?v=XGpk10x0WfE))

Kullanıcının **birden fazla** seçeneği aynı anda işaretleyebildiği kontroldür. İsim ön eki `cb`: `cbCheese`, `cbMushrooms`.

| | RadioButton | CheckBox |
|---|---|---|
| Kaç seçenek işaretlenir | Sadece bir | Sıfır, bir veya daha fazla |
| Kodda kontrol | `if / else if` | Ayrı ayrı `if` |
| Durum | `Checked` | `Checked` |
| Varsayılan event | `CheckedChanged` | `CheckedChanged` |

**Neden ayrı `if`?** `else if` zincirinde ilk doğru koşuldan sonrasına bakılmaz. Checkbox'ta birden fazla koşul aynı anda doğru olabildiği için her biri ayrı kontrol edilir:

```csharp
toppings = "";

if (cbCheese.Checked)
{
    toppings += cbCheese.Text + ", ";
}
if (cbMushrooms.Checked)
{
    toppings += cbMushrooms.Text + ", ";
}
```

`+=`, var olan yazının sonuna ekler. En başta `toppings = "";` yazılmazsa eski seçimler de listede kalır.

**Koşul operatörü (`? :`):** `if / else`'in kısa halidir. Koşul doğruysa `?` sonrasındaki, yanlışsa `:` sonrasındaki değer kullanılır:

```csharp
lblPizzaSelection.Text = toppings != ""
    ? toppings
    : "You did not select any topping.";
```

**Değişkeni sınıf seviyesinde tanımlamak:** Metot içinde tanımlanan değişken sadece o metotta kullanılır. `toppings` hem `PizzaSelection_CheckedChanged` hem `btnOrder_Click` içinde gerektiği için sınıfın içinde, metotların dışında tanımlanır.

**İki event'in görevi:**

- `CheckedChanged`: Seçim değiştikçe label'ı anında günceller.
- `btnOrder_Click`: Sipariş verilince özeti mesaj kutusunda gösterir.

Listenin sonunda fazladan bir virgül kalır (`Cheese, Mushrooms, `). Temizlemek için `toppings.TrimEnd(',', ' ')` kullanılabilir.

### 15. ComboBox kontrolü ([video](https://www.youtube.com/watch?v=Usuw1xrZ2jw))

Açılır listeden tek bir seçenek seçtirmek için kullanılır. Videoda isim ön eki `combo`: `comboVehicle`.

| Özellik | Görevi |
|---|---|
| `DropDownStyle` | `DropDown`: kullanıcı kutuya yazı da yazabilir. `DropDownList`: sadece listeden seçebilir |
| `Items` | Listedeki seçenekler |
| `SelectedItem` | Seçili öğe. Seçim yoksa `null` |
| `SelectedIndex` | Seçili öğenin sırası. İlk öğe `0`, seçim yoksa `-1` |

**Seçenek ekleme:** Properties'teki `Items` penceresinden de eklenebilir, ama koddan eklemek daha esnektir.

```csharp
comboVehicle.Items.Add("Car");          // tek öğe
comboVehicle.Items.AddRange(vehicle);   // dizideki bütün öğeler
```

`AddRange` ile yeni bir araç türü eklemek için sadece dizi değiştirilir:

```csharp
string[] vehicle = { "Car", "Mc", "Bus", "Bike", "Tram" };
```

**Başlangıçta seçili olan:** Öğeler eklendikten **sonra** yazılmalıdır. Liste boşken `0` seçmeye çalışmak hata verir.

```csharp
comboVehicle.SelectedIndex = 0;
```

**Seçileni okuma:** Önce seçim yapılmış mı diye bakılır, sonra değer yazıya çevrilir:

```csharp
if (comboVehicle.SelectedItem != null && regNumberOk)
{
    string type = comboVehicle.SelectedItem.ToString();
    lblParkingStatus.Text = regNumber + " (type) " + type;
}
```

`ToString()` gerekir, çünkü ComboBox öğeleri `object` tipinde saklar.

**CS8600 uyarısı:** Derleyici bu satırda `ToString()` sonucunun `null` olabileceğini hatırlatır. Videoda da vardır ve program çalışır. Gidermek için `string? type` yazılabilir.

Plaka boş bırakılırsa uyarı çıkmaz, label değişmeden kalır.

### 16. GroupBox kontrolü ([video](https://www.youtube.com/watch?v=GYsKI2in9dI))

GroupBox bir **kapsayıcıdır (container)**: başka kontrolleri içine alır, etrafına çerçeve ve başlık ekler. İsim ön eki `gb`: `gbPark`. Toolbox'ta **Containers** bölümündedir. Panel ve TabControl de kapsayıcıdır.

- Kontroller GroupBox'ın içine sürüklenerek eklenir.
- GroupBox taşınınca içindekiler de onunla birlikte taşınır.
- İçindeki kontrollerin `Location` değeri forma göre değil, GroupBox'ın sol üst köşesine göredir.

| Özellik | Görevi |
|---|---|
| `Text` | Çerçevenin başlığı |
| `Enabled` | `false` ise içindeki **bütün** kontroller pasif olur |

**`Enabled` ile akışı yönetmek:** Örnekte kullanıcı önce ödeme yapmalı, sonra park edebilmelidir. Grup başta kapatılır, ödeme butonuna basılınca açılır:

```csharp
public Form1()
{
    InitializeComponent();
    // ...
    gbPark.Enabled = false;
}

private void btnPay_Click(object sender, EventArgs e)
{
    gbPark.Enabled = true;
}
```

Grubu kapatmak, içindeki her kontrolü tek tek kapatmaktan daha kısadır. `btnPay` grubun dışında durur, içinde olsaydı o da pasif olurdu.

Her GroupBox ayrı bir kapsayıcı olduğu için radio button'lar kendi grubunda ayrı çalışır. Yani iki GroupBox varsa her birinden birer seçim yapılabilir (bkz. 13. ders).

### 17. Panel kontrolü ([video](https://www.youtube.com/watch?v=rViMTC_vbnU))

Panel de GroupBox gibi bir kapsayıcıdır ve aynı şekilde kullanılır. Videoda isim ön eki `panel`: `panelPark`.

| | GroupBox | Panel |
|---|---|---|
| Başlık (`Text`) | Var | Yok |
| Çerçeve | Her zaman görünür | Varsayılan olarak görünmez, `BorderStyle` ile eklenir |
| `Enabled` ile topluca açıp kapatma | Var | Var |
| Kaydırma çubuğu (`AutoScroll`) | Yok | Var |

Tasarım ekranında panelin etrafında görünen kesik çizgi sadece yerini gösterir, program çalışırken görünmez. Paneli belirginleştirmek için `BackColor` veya `BorderStyle` kullanılabilir.

Kod 16. dersle aynıdır, sadece kapsayıcının adı değişir:

```csharp
panelPark.Enabled = false;   // başta kapalı
panelPark.Enabled = true;    // ödeme yapılınca açılır
```

**Hangisi ne zaman?** Gruba başlık gerekiyorsa GroupBox, sadece kontrolleri bir arada tutmak gerekiyorsa Panel.

### 18. TabControl ([video](https://www.youtube.com/watch?v=9VJVWQr_Zp0))

TabControl, tek bir formda birden fazla **sekme (sayfa)** oluşturan kapsayıcıdır. Forma eklenince iki sayfayla gelir. Yani üç ayrı parça vardır, her birinin kendi özellikleri olur:

| Parça | Örnekteki adı | Görevi |
|---|---|---|
| TabControl | `tabControlParkingSystem` | Sekmelerin tamamı |
| TabPage | `tabPagePay` | Ödeme sayfası |
| TabPage | `tabPagePark` | Park sayfası |

- Sekmenin üstündeki yazı, sayfanın `Text` özelliğidir.
- Yeni sayfa eklemek için TabControl seçiliyken Properties penceresinin altındaki **Add Tab**, silmek için **Remove Tab** kullanılır.
- Kontroller, o an açık olan sayfanın içine sürüklenir.

**Koddan sekme değiştirme:** `SelectedTab` özelliğine açılacak sayfa atanır.

```csharp
// Constructor: program ödeme sayfasıyla açılsın
tabControlParkingSystem.SelectedTab = tabPagePay;

// Ödeme yapılınca park sayfasına geç
private void btnPay_Click(object sender, EventArgs e)
{
    panelPark.Enabled = true;
    tabControlParkingSystem.SelectedTab = tabPagePark;
}
```

İlk sayfa zaten varsayılan olarak açılır. Constructor'daki satır, hangi sayfanın açılacağını açıkça göstermek içindir.

Kullanıcı ödeme yapmadan da Park sekmesine tıklayabilir. Orada işlem yapamamasını sağlayan, 17. dersteki `panelPark.Enabled = false` satırıdır.

Toolbox'ın **Containers** bölümünde SplitContainer, FlowLayoutPanel ve TableLayoutPanel de vardır.

### 19. ListBox kontrolü ([video](https://www.youtube.com/watch?v=xDRn-qwCDpw))

ListBox, bilgileri alt alta bir liste olarak gösterir. Her öğe bir satırdır ve kullanıcı tıklayarak seçim yapabilir. Videoda isim ön eki `lbx`: `lbxName`.

| Kod | Ne yapar |
|---|---|
| `lbxName.Items.Add(name)` | Listenin sonuna ekler |
| `lbxName.Items.RemoveAt(index)` | Verilen sıradaki öğeyi siler |
| `lbxName.Items.Clear()` | Listeyi tamamen boşaltır |
| `lbxName.SelectedIndex` | Seçili satırın sıra numarası |
| `lbxName.SelectedItem` | Seçili öğenin kendisi (`object`) |

`SelectionMode` özelliği kaç satır seçilebileceğini belirler. Varsayılan `One`, yani tek seçimdir.

**Sıra numarası 0'dan başlar**, dizilerdeki gibi. Hiçbir şey seçili değilse `SelectedIndex` **-1** olur. Bu yüzden seçimi kullanmadan önce hep kontrol edilir:

```csharp
int index = lbxName.SelectedIndex;

if (index != -1)
{
    lbxName.Items.RemoveAt(index);
}
```

Bu kontrol olmazsa, seçim yapmadan Delete'e basınca program hata verir.

**`SelectedIndexChanged` eventi:** Seçim her değiştiğinde çalışır. Bu sayede Show Selection butonuna basmadan da seçim ekranda görünür. ListBox'ın varsayılan eventidir, tasarım ekranında listeye çift tıklayınca oluşur.

**Dikkat:** Bir isim silinince sağdaki yazı eski seçimi göstermeye devam eder. Silme sonrası seçim -1 olur, kod da yazıyı sadece seçim varken değiştirir. Videodaki program da böyle çalışır.

**CS8602 uyarısı:** `SelectedItem` boş (`null`) olabilir diye çıkar. `index != -1` kontrolü bunu zaten engellediği için zararsızdır.

Bu derste isimler yalnızca ekrandaki listede durur. Sonraki derste veriler ayrı bir koleksiyonda tutulup `DataSource` ile listeye bağlanır.

### 20. ListBox ve DataSource ([video](https://www.youtube.com/watch?v=7vS4UGcO9OA))

19\. derste isimler doğrudan ListBox'a yazılıyordu. Gerçek uygulamalarda veri ayrı bir yerde tutulur, ListBox sadece onu **gösterir**. Form aynı, değişen yalnızca kod.

```csharp
List<string> nameList = new List<string>();   // verinin durduğu yer

lbxName.DataSource = nameList;                // ListBox bu listeyi gösterir
```

Artık ekleme, silme ve temizleme ListBox'ta değil `nameList` üzerinde yapılır:

| 19. ders | 20. ders |
|---|---|
| `lbxName.Items.Add(name)` | `nameList.Add(name)` |
| `lbxName.Items.RemoveAt(index)` | `nameList.RemoveAt(index)` |
| `lbxName.Items.Clear()` | `nameList.Clear()` |
| `lbxName.SelectedItem.ToString()` | `nameList[index]` |

Satır numarası ikisinde de aynıdır: ListBox'taki 0. satır, listenin 0. elemanıdır.

**Ekranı yenileme:** `List` değişince ListBox bunu kendisi fark etmez. Bağlantı koparılıp yeniden kurulur. Bu iki satır üç yerde tekrarlandığı için metoda alındı:

```csharp
void RefreshGUI()
{
    lbxName.DataSource = null;
    lbxName.DataSource = nameList;
}
```

**Dikkat:** `DataSource` bağlıyken `lbxName.Items.Add(...)` kullanılamaz, program hata verir. Veri hep listeye eklenmelidir.

Show Selection butonu sonucu bu kez `MessageBox.Show(...)` ile küçük bir pencerede gösterir. Videodaki "You selecte" ve `RefereshGUI` yazım hataları burada düzeltildi.

### 21. İsim listesi uygulaması ([video](https://www.youtube.com/watch?v=cuMNG2pIT0Y))

Öğrenilenleri birleştiren bir uygulama: TextBox, ComboBox, ListBox, RadioButton ve `List`. Kişiler `"isim:cinsiyet"` biçiminde tek bir metin olarak tutulur:

```csharp
List<string> nameList = new List<string>()
{ "Salar:male", "Sarah:female", "Peter:male" };
```

**`Split` ile metni bölme:** Filtreleme için metnin cinsiyet kısmı ayrılır.

```csharp
string[] splitName = "Salar:male".Split(':');
// splitName[0] -> "Salar"
// splitName[1] -> "male"
```

**Filtreleme nasıl çalışır?**

1. Boş bir geçici liste oluşturulur (`tempName`).
2. Ana listenin tüm elemanları sırayla gezilir.
3. Cinsiyeti uyanlar geçici listeye eklenir.
4. ListBox'a geçici liste bağlanır.

Ana liste hiç değişmez. Bu yüzden **All** seçilince herkes geri gelir.

**Tek event, üç buton:** Üç RadioButton da aynı `RadioGender_CheckedChange` metoduna bağlıdır. Metot, hangisinin seçili olduğuna `if / else if` ile bakar.

**ComboBox `DropDownStyle = DropDownList`:** Kullanıcı kendi yazısını giremez, sadece listeden seçer.

**Dikkat edilecekler:**

- Bir filtre açıkken yeni isim eklenince liste filtresiz görünür, çünkü `UpdateGUI` her zaman ana listeyi bağlar.
- İsmin içinde `:` varsa cinsiyet yanlış yerden okunur ve o kişi filtrelerde çıkmaz.
- CS8600 ve CS8602 uyarıları `SelectedItem` boş olabilir diye çıkar. Açılışta ilk cinsiyet seçildiği için burada zararsızdır.

### 22. ListView kontrolü ([video](https://www.youtube.com/watch?v=UmXRcuvDs0Y))

ListView, ListBox'ın gelişmişidir: veriler **sütunlara** ayrılabilir. Videoda isim ön eki `lv`: `lvStudentInformation`.

| Özellik | Değer | Ne sağlar |
|---|---|---|
| `View` | `Details` | Sütunların görünmesi. Bu ayarlanmazsa sütunlar görünmez |
| `FullRowSelect` | `True` | Tıklayınca tüm satırın seçilmesi |
| `MultiSelect` | `False` | Aynı anda tek satır seçilmesi |

Sütun eklemek için kontrolün sağ üstündeki küçük oka tıklanıp **Edit Columns** seçilir.

**Satır ekleme:** Bir satır, `ListViewItem` nesnesidir. İlk sütun parantez içinde, diğerleri sırayla `SubItems.Add` ile verilir.

```csharp
ListViewItem singleRow = new ListViewItem(code);   // 1. sütun
singleRow.SubItems.Add(name);                      // 2. sütun
singleRow.SubItems.Add(grade);                     // 3. sütun

lvStudentInformation.Items.Add(singleRow);
```

**Seçili satırı okuma:** `SelectedItems` bir koleksiyondur. Tek seçim olsa bile `[0]` yazmak gerekir.

```csharp
ListViewItem selectedRow = lvStudentInformation.SelectedItems[0];

string id = selectedRow.Text;                 // 1. sütun
string name = selectedRow.SubItems[1].Text;   // 2. sütun
string grade = selectedRow.SubItems[2].Text;  // 3. sütun
```

Satıra çift tıklayınca (`DoubleClick` eventi) bilgiler MessageBox'ta gösterilir. Silmeden önce `SelectedItems.Count > 0` ile seçim olup olmadığına bakılır.

**Videodaki hata ve çözümü:** Videodaki programda not seçmeden **Add**'e basınca hata çıkar, çünkü `SelectedItem` boştur (`null`) ve `ToString()` çağrılamaz. CS8602 uyarısı tam olarak bunu söyler. Burada iki ayarla düzeltildi:

```csharp
comboGrade.Items.AddRange(grades);
comboGrade.SelectedIndex = 0;        // açılışta ilk not seçili gelir
```

İkincisi, `comboGrade` kutusunun `DropDownStyle` özelliği `DropDownList` yapıldı. Böylece kutuya listede olmayan bir not yazılamaz. Uyarı derlemede hâlâ görünür ama artık zararsızdır.

### 23. MenuStrip ([video](https://www.youtube.com/watch?v=c0AKsOGC3Z8))

MenuStrip, formun üstüne menü ekler (Visual Studio'daki File, Edit gibi). Forma sürüklenince en üste yerleşir, adı da tasarım ekranının altındaki alanda görünür.

Menüler **Type Here** yazan kutulara yazılarak oluşturulur:

```
File
├── Open
├── Close
├── Save
└── Exit
    ├── Exit only form
    └── Exit application
```

- Aşağıya yazılan, aynı menünün yeni seçeneği olur.
- Sağa yazılan, o seçeneğin alt menüsü olur.
- Her seçenek aslında bir `ToolStripMenuItem` nesnesidir ve kendi `Click` eventi vardır. Seçeneğe çift tıklayınca event oluşur.

```csharp
private void exitToolStripMenuItem_Click(object sender, EventArgs e)
{
    Application.Exit();   // tüm programı kapatır
}
```

Videoda yalnızca **Exit** seçeneğine kod yazılır. Diğer seçenekler ve Exit'in iki alt menüsü tıklanınca henüz bir şey yapmaz. Alt menüler gerçekten kullanılacaksa kod Exit'ten alınıp onlara yazılmalıdır: sadece formu kapatmak için `Close()`, tüm programı kapatmak için `Application.Exit()`.

### 24. MessageBox.Show() ([video](https://www.youtube.com/watch?v=IBr2g_YxRm4))

MessageBox, kullanıcıya küçük bir mesaj penceresi gösterir. Tasarım ekranından eklenmez, doğrudan koddan çağrılır: `MessageBox.Show(...)`.

Parantez içine en fazla beş ana bilgi verilir. Sadece ilki zorunludur, sıraları değişmez:

| Sıra | Ne | Örnek |
|---|---|---|
| 1 | Mesaj metni | `"You have error in your code!"` |
| 2 | Pencere başlığı | `"Error Message"` |
| 3 | Butonlar | `MessageBoxButtons.YesNoCancel` |
| 4 | İkon | `MessageBoxIcon.Error` |
| 5 | Varsayılan buton | `MessageBoxDefaultButton.Button3` |

```csharp
MessageBox.Show("You have error in your code!", "Error Message",
    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Error,
    MessageBoxDefaultButton.Button3);
```

- **Varsayılan buton**, pencere açılınca seçili gelen butondur. Enter'a basınca o çalışır. `Button3` üçüncü butondur, yani burada Cancel.
- Sık kullanılan diğer butonlar: `OK`, `OKCancel`, `YesNo`, `RetryCancel`.
- Sık kullanılan diğer ikonlar: `Warning`, `Information`, `Question`.
- Buton yazıları Windows'un dilinde görünür. Videoda İsveççe olmasının nedeni budur.

Kullanıcının hangi butona bastığını okumak 25. dersin konusudur.

### 25. MessageBox'tan cevap okuma ([video](https://www.youtube.com/watch?v=vmSxnYrUNL8))

`MessageBox.Show`, kullanıcının bastığı butonu `DialogResult` türünde geri verir. Cevabı kullanmak için bir değişkene atmak yeterlidir:

```csharp
DialogResult userSelection = MessageBox.Show("You have error in your code!", "Error Message",
    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Error,
    MessageBoxDefaultButton.Button3);

if (DialogResult.Yes == userSelection)
{
    lblUserSelection.Text = "You selected Yes";
}
```

- `DialogResult` bir **enum**'dur, yani önceden belirlenmiş seçenekler listesi: `Yes`, `No`, `Cancel`, `OK` gibi.
- Pencere kapanana kadar program o satırda bekler. Sonraki satırlar cevap geldikten sonra çalışır.
- Pencere sağ üstteki X ile kapatılırsa cevap `Cancel` olur.

### 26. Alışveriş listesi uygulaması ([video](https://www.youtube.com/watch?v=pEF1-SMC_nM))

Kursun büyük uygulaması. Önceki derslerden MenuStrip, GroupBox, ComboBox, ListBox, `DataSource` ve MessageBox bir arada kullanılır.

| Parça | Ne yapar |
|---|---|
| File > Exit | Onay sorar, **Yes** denirse programı kapatır |
| Add | Ürün, miktar ve birimi tek satır olarak listeye ekler |
| Remove | Onay sorar, **Yes** denirse seçili ürünü siler |
| Alttaki kırmızı yazı | Seçim yapmadan Remove'a basılınca görünür |

**Sayı kontrolü:** Miktar `double.TryParse` ile çevrilir. Yazılan şey sayı değilse program hata vermez, sadece `false` döner ve ürün eklenmez.

```csharp
double amount = 0;
bool amountOk = double.TryParse(tbxAmount.Text, out amount);
```

**Silmeden önce onay:** Varsayılan buton `Button2`, yani **No**. Yanlışlıkla Enter'a basılırsa bir şey silinmez.

```csharp
if (deleteConfirmation == DialogResult.Yes)
{
    shoppingList.RemoveAt(index);
    UpdateGUI();
}
```

**Hata yazısı (`lblError`):** Formun altına `Dock = Bottom` ile yapışır ve başta gizlidir (`Visible = false`). Listeden bir satır seçilince `SelectedIndexChanged` eventi yazıyı tekrar gizler.

**Satır metni:** `$"{item}\t\t {amount} {unit}"` içindeki `\t` sekme boşluğudur. ListBox yazı tipi Courier New'dir, bu yazı tipinde tüm harfler aynı genişliktedir.

**Videodan farklar:**

- Videoda silme onayında çıkış mesajının metni kalmış. Burada "Do you really want to remove the item?" yazar.
- "shoping" ve "gallan" yazımları düzeltildi.
- Birim kutusu `DropDownList` yapıldı. Böylece listede olmayan bir birim yazılıp program hataya düşürülemez. CS8600 ve CS8602 uyarıları bu yüzden burada zararsızdır.

### 27. Birden fazla form ([video](https://www.youtube.com/watch?v=rf7X05ufPPA))

Bir uygulamada birden fazla form olabilir: ayarlar, hakkında, kullanıcı sözleşmesi gibi. Formlar artınca anlamlı isim vermek gerekir. Videoda isim ön eki `frm`: `frmMain` (ana form), `frmAboutUs` (hakkında formu).

**Yeni form ekleme:** Projeye sağ tık > **Add** > **Form (Windows Forms)**.

**İkinci formu açma** iki adımdır: önce formdan bir nesne oluşturulur, sonra gösterilir.

```csharp
frmAboutUs fAbout = new frmAboutUs();
fAbout.ShowDialog();
```

| Metot | Ana form kullanılabilir mi? | Sonraki satır ne zaman çalışır? |
|---|---|---|
| `Show()` | Evet, ikisi birlikte kullanılır | Hemen |
| `ShowDialog()` | Hayır, önce açılan form kapatılmalı | Açılan form kapanınca |

MessageBox da `ShowDialog()` gibi davranır: kapatmadan arkadaki forma dönülemez.

**Hangi form önce açılır?** `Program.cs` belirler. Başka bir formla başlamak için parantez içi değiştirilir:

```csharp
Application.Run(new frmMain());
```

Bu form kapanınca program da kapanır.

Formlar arasında veri taşıma bu kursta anlatılmaz. Eğitmen, kanalındaki ayrı videoları önerir.
