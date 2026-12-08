using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ResourcesCatalogEngine;

namespace ResourcesCatalogMaui;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ResourceSearcher searcher;
    private readonly ReportMaker reportMaker = new ReportMaker();
    private readonly XmlValidator validator = new XmlValidator();
    private readonly string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

    private List<Resource> allResources = new List<Resource>();
    private string xmlPath = "";

    private ISearchStrategy selectedStrategy;
    private string filePath = "Файл не обрано";
    private string name = "";
    private string author = "";
    private string faculty = "";
    private string department = "";
    private string selectedType;
    private string selectedAttribute;
    private string selectedAttributeValue;
    private string status = "";

    public MainViewModel()
    {
        Strategies = new List<ISearchStrategy>
        {
            new DomSearchStrategy(),
            new SaxSearchStrategy(),
            new LinqSearchStrategy()
        };
        selectedStrategy = Strategies[0];
        searcher = new ResourceSearcher(selectedStrategy);

        OpenCommand = new Command(async () => await OpenAsync());
        SearchCommand = new Command(Search);
        ClearCommand = new Command(Clear);
        HtmlCommand = new Command(MakeHtml);
        ExitCommand = new Command(async () => await ExitAsync());
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public bool ExitConfirmed { get; private set; }

    public List<ISearchStrategy> Strategies { get; }
    public ObservableCollection<string> Types { get; } = new ObservableCollection<string>();
    public ObservableCollection<string> AttributeNames { get; } = new ObservableCollection<string>();
    public ObservableCollection<string> AttributeValues { get; } = new ObservableCollection<string>();
    public ObservableCollection<Resource> Results { get; } = new ObservableCollection<Resource>();

    public ICommand OpenCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand HtmlCommand { get; }
    public ICommand ExitCommand { get; }

    public ISearchStrategy SelectedStrategy
    {
        get => selectedStrategy;
        set
        {
            if (value == null)
            {
                return;
            }
            searcher.SetStrategy(value);
            SetField(ref selectedStrategy, value);
        }
    }

    public string FilePath
    {
        get => filePath;
        set => SetField(ref filePath, value);
    }

    public string Name
    {
        get => name;
        set => SetField(ref name, value);
    }

    public string Author
    {
        get => author;
        set => SetField(ref author, value);
    }

    public string Faculty
    {
        get => faculty;
        set => SetField(ref faculty, value);
    }

    public string Department
    {
        get => department;
        set => SetField(ref department, value);
    }

    public string SelectedType
    {
        get => selectedType;
        set => SetField(ref selectedType, value);
    }

    public string SelectedAttribute
    {
        get => selectedAttribute;
        set
        {
            if (SetField(ref selectedAttribute, value))
            {
                FillAttributeValues();
            }
        }
    }

    public string SelectedAttributeValue
    {
        get => selectedAttributeValue;
        set => SetField(ref selectedAttributeValue, value);
    }

    public string Status
    {
        get => status;
        set => SetField(ref status, value);
    }

    private async Task OpenAsync()
    {
        FilePickerFileType xmlType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".xml" } }
        });

        FileResult file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Оберіть XML-файл",
            FileTypes = xmlType
        });
        if (file == null)
        {
            return;
        }

        try
        {
            List<string> errors = validator.Validate(file.FullPath, Path.Combine(dataFolder, "resources.xsd"));
            if (errors.Count > 0)
            {
                Status = "Файл не відповідає схемі: " + errors[0];
                return;
            }

            allResources = searcher.LoadAll(file.FullPath);
            xmlPath = file.FullPath;
            FilePath = xmlPath;
            FillLists();
            Clear();
            Status = "Файл завантажено, ресурсів: " + allResources.Count;
        }
        catch (Exception ex)
        {
            Status = "Помилка: " + ex.Message;
        }
    }

    private void FillLists()
    {
        Types.Clear();
        foreach (string type in allResources.Select(r => r.Type).Distinct().OrderBy(t => t))
        {
            Types.Add(type);
        }

        AttributeNames.Clear();
        foreach (string attributeName in allResources.SelectMany(r => r.Attributes.Keys).Distinct().OrderBy(a => a))
        {
            AttributeNames.Add(attributeName);
        }
    }

    private void FillAttributeValues()
    {
        AttributeValues.Clear();
        SelectedAttributeValue = null;

        if (string.IsNullOrEmpty(selectedAttribute))
        {
            return;
        }

        IEnumerable<string> values = allResources
            .Where(r => r.Attributes.ContainsKey(selectedAttribute))
            .Select(r => r.Attributes[selectedAttribute])
            .Distinct()
            .OrderBy(v => v);

        foreach (string value in values)
        {
            AttributeValues.Add(value);
        }
    }

    private void Search()
    {
        if (xmlPath == "")
        {
            Status = "Спочатку оберіть XML-файл";
            return;
        }

        try
        {
            SearchFilter filter = new SearchFilter
            {
                Name = Name ?? "",
                Author = Author ?? "",
                Faculty = Faculty ?? "",
                Department = Department ?? "",
                Type = SelectedType ?? "",
                AttributeName = SelectedAttribute ?? "",
                AttributeValue = SelectedAttributeValue ?? ""
            };

            List<Resource> found = searcher.Search(xmlPath, filter);

            Results.Clear();
            foreach (Resource resource in found)
            {
                Results.Add(resource);
            }
            Status = "Знайдено: " + found.Count + " (" + searcher.StrategyName + ")";
        }
        catch (Exception ex)
        {
            Status = "Помилка: " + ex.Message;
        }
    }

    private void Clear()
    {
        Name = "";
        Author = "";
        Faculty = "";
        Department = "";
        SelectedType = null;
        SelectedAttribute = null;
        SelectedAttributeValue = null;
        Results.Clear();
        Status = "";
    }

    private void MakeHtml()
    {
        if (xmlPath == "")
        {
            Status = "Спочатку оберіть XML-файл";
            return;
        }

        try
        {
            string htmlPath = Path.Combine(Path.GetDirectoryName(xmlPath), "ResourcesReport.html");
            reportMaker.MakeHtml(xmlPath, Path.Combine(dataFolder, "resources.xslt"), htmlPath);
            Status = "HTML збережено: " + htmlPath;
            Process.Start(new ProcessStartInfo(htmlPath) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Status = "Помилка: " + ex.Message;
        }
    }

    public async Task ExitAsync()
    {
        Page page = Application.Current.Windows[0].Page;
        bool yes = await page.DisplayAlert("Вихід", "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні");
        if (yes)
        {
            ExitConfirmed = true;
            Application.Current.Quit();
        }
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
