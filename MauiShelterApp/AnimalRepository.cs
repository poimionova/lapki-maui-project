using System.Text.Json;
using Microsoft.Maui.Storage;
namespace MauiShelterApp;
public class AnimalRepository {
 const string Key="lapki_animals_json";
 public List<Animal> Load(){var json=Preferences.Default.Get(Key,"");if(!string.IsNullOrWhiteSpace(json)){try{return JsonSerializer.Deserialize<List<Animal>>(json)??Seed();}catch{}}return Seed();}
 static List<Animal> Seed()=>new(){new(){Id=1,Name="Мята",Age="2 года",Character="Ласковая, спокойная",Description="Любит внимание и тихие игры.",Vaccinated=true},new(){Id=2,Name="Тимофей",Age="Около 4 лет",Character="Независимый, любознательный",Description="Любит наблюдать и играть.",Vaccinated=true},new(){Id=3,Name="Плюша",Age="1 год",Character="Осторожная, добрая",Description="Сначала присматривается к человеку.",Vaccinated=false},new(){Id=4,Name="Барсик",Age="3 года",Character="Общительный, активный",Description="Любит играть.",Vaccinated=true,Adopted=true}};
 public void Save(IEnumerable<Animal> animals)=>Preferences.Default.Set(Key,JsonSerializer.Serialize(animals));
}