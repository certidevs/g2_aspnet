using System.ComponentModel.DataAnnotations;

namespace G2AspNet.Models;

public enum AutonomousCommunityType
{
    [Display(Name = "Andalucía")]
    Andalucia,
    [Display(Name = "Aragón")]
    Aragon,
    [Display(Name = "Asturias")]
    Asturias,
    [Display(Name = "Islas Baleares")]
    IslasBaleares,
    [Display(Name = "Canarias")]
    Canarias,
    [Display(Name = "Cantabria")]
    Cantabria,
    [Display(Name = "Castilla-La Mancha")]
    CastillaLaMancha,
    [Display(Name = "Castilla y León")]
    CastillaYLeon,
    [Display(Name = "Cataluña")]
    Cataluna,
    [Display(Name = "Comunidad Valenciana")]
    ComunidadValenciana,
    [Display(Name = "Extremadura")]
    Extremadura,
    [Display(Name = "Galicia")]
    Galicia,
    [Display(Name = "Comunidad de Madrid")]
    ComunidadDeMadrid,
    [Display(Name = "Región de Murcia")]
    RegionDeMurcia,
    [Display(Name = "Navarra")]
    Navarra,
    [Display(Name = "País Vasco")]
    PaisVasco,
    [Display(Name = "La Rioja")]
    LaRioja,
    [Display(Name = "Ceuta")]
    Ceuta,
    [Display(Name = "Melilla")]
    Melilla
}