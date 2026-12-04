namespace Sicofri.App.Controls;

/// <summary>
/// Un Entry normal, pero sin la linea (Android) ni el borde (Windows) que dibuja cada plataforma.
/// Se usa dentro de un Border que pone su propio marco redondeado, como en el login.
/// El cambio visual se aplica en MauiProgram (EntryHandler.Mapper).
/// </summary>
public class EntradaSinBorde : Entry
{
}//Fin de la clase EntradaSinBorde