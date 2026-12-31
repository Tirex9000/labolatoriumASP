using System.ComponentModel.DataAnnotations;
using labapp.Models;
using Microsoft.AspNetCore.Mvc;

namespace labapp.Gravity.Models;

[ModelMetadataType(typeof(BookMetadata))]
public partial class Book { }                          // druga część wygenerowanej klasy

public class BookMetadata                              // te same nazwy właściwości co w encji
{
	[Display(Name = "Tytuł")]
	[Required(ErrorMessage = "Tytuł jest wymagany"), StringLength(400, MinimumLength = 2)]
	public string? Title { get; set; }

	[Display(Name = "ISBN-13"), Required, Isbn]        // atrybut z Lab 2
	public string? Isbn13 { get; set; }

	[Display(Name = "Język"), Required(ErrorMessage = "Wybierz język")]
	public int? LanguageId { get; set; }

	[Display(Name = "Liczba stron"), Range(1, 20000)]
	public int? NumPages { get; set; }

	[Display(Name = "Data wydania"), DataType(DataType.Date)]
	public DateOnly? PublicationDate { get; set; }

	[Display(Name = "Wydawca")] public int? PublisherId { get; set; }
	// … Language, Publisher, Authors
}