# Plan Alimentar - Aplicatie C# .NET Framework 4.7.2

## Descriere
Aceasta este o aplicatie console in C# care calculeaza necesarul caloric pentru un plan alimentar bazat pe deficit caloric, folosind formula Mifflin-St Jeor.

## Cerinte
- .NET Framework 4.7.2 sau superior
- Visual Studio 2019/2022 sau MSBuild
- Pachetul NuGet: Newtonsoft.Json (versiunea 13.0.3)

## Instalare

### Pasul 1: Restaurare pachete NuGet
Deschideti Package Manager Console in Visual Studio si rulati:
```
Update-Package -reinstall
```

Sau din linia de comanda:
```
nuget restore NutritionPlan.sln
```

### Pasul 2: Construirea proiectului
In Visual Studio: Build -> Build Solution

Sau din linia de comanda:
```
msbuild NutritionPlan.csproj
```

## Utilizare

La rulare, aplicatia va cere urmatoarele informatii:
1. **Inaltime** (cm)
2. **Greutate** (kg)
3. **Varsta** (ani)
4. **Sex** (M/F)
5. **Nivel activitate fizica** (1-Sedentar, 2-Moderat, 3-Intens)

Dupa introducerea datelor, aplicatia va afisa:
- BMR (Metabolismul bazal)
- TDEE (Necesarul zilnic total de calorii)
- Necesarul caloric pentru deficit (TDEE - 500 calorii)

### Generare plan alimentar cu OpenAI (optional)
Puteti introduce o cheie API OpenAI pentru a genera un plan alimentar personalizat. Daca nu doriti, apasati Enter pentru a sari peste aceasta etapa.

## Formula de calcul
Aplicatia foloseste formula **Mifflin-St Jeor** pentru calculul BMR:

- Pentru barbati: `BMR = (10 × greutate) + (6.25 × inaltime) - (5 × varsta) + 5`
- Pentru femei: `BMR = (10 × greutate) + (6.25 × inaltime) - (5 × varsta) - 161`

Factori de activitate:
- Sedentar: 1.2
- Moderat: 1.55
- Intens: 1.725

## Structura fisierelor
```
NutritionPlan/
├── NutritionPlan.csproj    # Fisierul de proiect
├── Program.cs              # Codul sursa principal
├── packages.config         # Dependinte NuGet
└── README.md               # Acest fisier
```

## Nota
Deficitul caloric implicit este de 500 de calorii pe zi, ceea ce ar trebui sa rezulte intr-o pierdere in greutate de aproximativ 0.5 kg pe saptamana.
