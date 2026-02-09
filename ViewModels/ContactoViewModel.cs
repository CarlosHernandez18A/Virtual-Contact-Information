using CommunityToolkit.Mvvm.Input;
using LabSemana3.Models;
using LabSemana3.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

public class ContactoViewModel : INotifyPropertyChanged
{
    private readonly IContactoRepository _repo;

    public ObservableCollection<Contacto> Contactos { get; set; }

    private int _conteo;
    public int Conteo
    {
        get => _conteo;
        set
        {
            _conteo = value;
            OnPropertyChanged();
        }
    }

    public ICommand AgregarContactoCommand { get; }
    public ICommand ContarContactosCommand { get; }

    public ContactoViewModel(IContactoRepository repo)
    {
        _repo = repo;

        Contactos = new ObservableCollection<Contacto>(_repo.ObtenerTodos());

        AgregarContactoCommand = new RelayCommand(AgregarContacto);
        ContarContactosCommand = new RelayCommand(ContarContactos);
    }

    private void AgregarContacto()
    {
        var contacto = new Contacto(
            "Carlitos Royale",
            "crcarlitosway@gmail.com",
            "9999-9999"
        );

        _repo.Agregar(contacto);
        Contactos.Add(contacto);
    }

    private void ContarContactos()
    {
        Conteo = _repo.Contar();
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}