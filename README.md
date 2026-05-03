# Dossier del projecte

## 1. Justificacio i motivacio del projecte

Aquest projecte es una aplicacio web feta amb ASP.NET Core MVC que utilitza la PokeAPI per buscar informacion d'un Pokemon pel seu nom.

He triat aquesta idea perquè es una tematica coneguda, visual i facil d'entendre. L'objectiu principal ha estat practicar l'estructura MVC, el consum d'una API externa i la presentacio de dades en una pagina web senzilla.

## 2. Esquema d'arquitectura

L'aplicacio segueix l'arquitectura **MVC**:

```text
Usuari
  |
  v
Navegador / Ruta HTTP
  |
  v
Controlador (HomeController)
  |
  v
Servei (PokemonService)
  |
  v
PokeAPI (servei web extern)
  |
  v
Models / ViewModels
  |
  v
Vista Razor (Index.cshtml)
  |
  v
Resposta HTML al navegador
```

## 3. Explicacio del codi segons MVC

### Model

El model es troba a `Models/PokemonViewModel.cs`. Aqui es guarden les dades del Pokemon que despres es mostren a la pagina, com el nom, la imatge, el pes, l'altura i les habilitats.

### Controlador

El controlador es `HomeController`. La seva feina es rebre la cerca que fa l'usuari, demanar la informacio al servei i enviar-la a la vista.

### Vista

La vista principal es `Views/Home/Index.cshtml`. Es la part visual de l'aplicacio, on es veu el formulari de cerca i la fitxa del Pokemon.

### Servei

El servei es `PokemonService`, dins de `Services/Services.cs`. Aquest servei fa la connexio amb la PokeAPI, rep les dades en format JSON i les prepara perquè l'aplicacio les pugui mostrar.

## 4. Funcionament general

1. L'usuari escriu el nom d'un Pokemon.
2. El controlador rep la peticio.
3. El servei consulta la PokeAPI.
4. Les dades tornen a l'aplicacio.
5. La vista mostra la informacio a la pantalla.

## 5. Conclusio

Aquest projecte m'ha servit per entendre millor com funciona l'arquitectura MVC en una aplicacio real. Tambe m'ha ajudat a practicar el consum de dades externes i la separacio entre la logica del programa i la part visual.
