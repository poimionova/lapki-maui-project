using System.Collections.ObjectModel;
namespace MauiShelterApp;
public partial class MainPage : ContentPage {
 readonly AnimalRepository repo=new(); readonly ObservableCollection<Animal> animals=new(); bool management;
 public MainPage(){InitializeComponent();foreach(var a in repo.Load())animals.Add(a);AnimalsView.ItemsSource=animals;StatusPicker.SelectedIndex=0;Refresh();}
 void Refresh(){string q=SearchBox.Text?.Trim()??"";int s=StatusPicker.SelectedIndex;AnimalsView.ItemsSource=animals.Where(a=>(q==""||a.Name.Contains(q,StringComparison.OrdinalIgnoreCase)||a.Character.Contains(q,StringComparison.OrdinalIgnoreCase))&&(s==0||(s==1&&!a.Adopted)||(s==2&&a.Adopted))).ToList();SummaryLabel.Text=$"В каталоге: {((System.Collections.ICollection)AnimalsView.ItemsSource).Count} питомцев";AddPanel.IsVisible=management;}
 void SearchChanged(object sender,TextChangedEventArgs e)=>Refresh(); void FilterChanged(object sender,EventArgs e)=>Refresh();
 void CatalogClicked(object sender,EventArgs e){management=false;Refresh();} void ManagementClicked(object sender,EventArgs e){management=true;Refresh();}
 async void SaveClicked(object sender,EventArgs e){if(string.IsNullOrWhiteSpace(NameEntry.Text)||string.IsNullOrWhiteSpace(AgeEntry.Text)||string.IsNullOrWhiteSpace(CharacterEntry.Text)){await DisplayAlert("Проверка","Заполните кличку, возраст и характер.","ОК");return;}int id=animals.Count==0?1:animals.Max(x=>x.Id)+1;animals.Insert(0,new Animal{Id=id,Name=NameEntry.Text.Trim(),Age=AgeEntry.Text.Trim(),Character=CharacterEntry.Text.Trim(),Description=DescriptionEntry.Text?.Trim()??"",Vaccinated=VaccinatedCheck.IsChecked});repo.Save(animals);NameEntry.Text=AgeEntry.Text=CharacterEntry.Text=DescriptionEntry.Text="";VaccinatedCheck.IsChecked=false;Refresh();}
 async void DetailsClicked(object sender,EventArgs e){if((sender as Button)?.CommandParameter is not Animal a)return;await DisplayAlert(a.Name,$"{a.Age}\n{a.Character}\n{a.Description}\n{a.VaccinationText}\n{a.StatusText}","Закрыть");}
 void ToggleClicked(object sender,EventArgs e){if((sender as Button)?.CommandParameter is not Animal a)return;a.Adopted=!a.Adopted;repo.Save(animals);Refresh();}
}