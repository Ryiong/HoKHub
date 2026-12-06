using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HoKHub.Models
{
    public abstract class Observable : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Set<T>(ref T field, T value, [CallerMemberName] string? name = null, params string[] also)
        {
            if (Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            foreach (var other in also)
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(other));
        }
    }

    public class Slot : Observable
    {
        private ImageSource? _image;
        private string _name = "";
        private bool _isActive;
        private bool _enabled = true;

        public Slot(bool isBan, ObservableCollection<Slot> group)
        {
            IsBan = isBan;
            Group = group;
        }

        public bool IsBan { get; }
        public ObservableCollection<Slot> Group { get; }

        public ImageSource? Image { get => _image; private set => Set(ref _image, value, also: nameof(IsEmpty)); }
        public string Name { get => _name; private set => Set(ref _name, value); }
        public bool IsEmpty => _image == null;
        public bool IsActive { get => _isActive; set => Set(ref _isActive, value); }
        /// <summary>Ô cấm vượt số lượt cấm sẽ bị ẩn.</summary>
        public bool Enabled { get => _enabled; set => Set(ref _enabled, value); }

        public void Fill(string name, ImageSource? image) { Name = name; Image = image; }
        public void Clear() { Name = ""; Image = null; }
    }

    public class BanPickState : Observable
    {
        private string _teamA = "Đội A";
        private string _teamB = "Đội B";
        private ImageSource? _background;
        private bool _exporting;

        public BanPickState()
        {
            BansA = Create(6, true);
            BansB = Create(6, true);
            PicksA = Create(5, false);
            PicksB = Create(5, false);
            SetBanCount(5);
        }

        public ObservableCollection<Slot> BansA { get; }
        public ObservableCollection<Slot> BansB { get; }
        public ObservableCollection<Slot> PicksA { get; }
        public ObservableCollection<Slot> PicksB { get; }

        public string TeamA { get => _teamA; set => Set(ref _teamA, value); }
        public string TeamB { get => _teamB; set => Set(ref _teamB, value); }
        public ImageSource? BackgroundImage { get => _background; set => Set(ref _background, value); }

        public bool IsExporting { get => _exporting; set => Set(ref _exporting, value); }
        public Slot? Active { get; private set; }

        public int BanCount { get; private set; }

        public void SetBanCount(int count)
        {
            BanCount = count;
            for (int i = 0; i < BansA.Count; i++)
                BansA[i].Enabled = BansB[i].Enabled = i < count;
            if (Active is { Enabled: false })
                Select(null);
        }

        public void Select(Slot? slot)
        {
            if (Active != null) Active.IsActive = false;
            Active = slot;
            if (slot != null) slot.IsActive = true;
        }

        public bool Assign(string name, ImageSource? image)
        {
            if (Active is not Slot slot) return false;

            slot.Fill(name, image);
            var group = slot.Group;
            Select(null);
            for (int i = group.IndexOf(slot) + 1; i < group.Count; i++)
            {
                if (group[i].Enabled && group[i].IsEmpty)
                {
                    Select(group[i]);
                    break;
                }
            }
            return true;
        }

        private static ObservableCollection<Slot> Create(int count, bool isBan)
        {
            var list = new ObservableCollection<Slot>();
            for (int i = 0; i < count; i++)
                list.Add(new Slot(isBan, list));
            return list;
        }
    }
}