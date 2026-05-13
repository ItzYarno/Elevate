
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;
using System;
using System.Linq;
using System.Globalization;
using Elevate.Domain.Interfaces;
using Elevate.api.Contracts.Reponses;
using Microsoft.AspNetCore.Authorization;

namespace Elevate_api.Controllers
{
    [Authorize]
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("sessionpdf")]
    public class PdfDemoController(ISessionService sessionService) : ControllerBase
    {
        private string? GetUserId() => User.FindFirst("sub")?.Value;

        [HttpGet("yearly")]
        public IActionResult GetYearlySessionsPdf()
        {
            try
            {
                var userId = GetUserId();
                if (userId == null) return Forbid();

                // Haal alle sessies van het afgelopen jaar op
                var sessions = 
                sessionService.GetSessionsByMonths(12, userId)
                    .OrderByDescending(s => s.StartSession)
                    .ToList();

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.Header().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text($"Jaaroverzicht klimsessies").FontSize(22).Bold();
                                col.Item().Text($"User: {userId}").FontSize(10).Italic().FontColor(Colors.Grey.Darken2);
                                col.Item().Text($"Periode: {DateTime.Now.AddMonths(-12):d MMM yyyy} - {DateTime.Now:d MMM yyyy}").FontSize(10);
                            });
                            row.ConstantItem(60).Image(Placeholders.Image(60, 60));
                        });
                        page.Content().Column(col =>
                        {
                            col.Item().Text($"Aantal sessies: {sessions.Count}").FontSize(14).Bold().FontColor(Colors.Blue.Medium);
                            if (sessions.Count == 0)
                            {
                                col.Item().Text("Geen sessies gevonden voor het afgelopen jaar.").FontColor(Colors.Red.Medium);
                            }
                            else
                            {
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(30); // #
                                        columns.RelativeColumn(2); // Locatie
                                        columns.RelativeColumn(2); // Start
                                        columns.RelativeColumn(2); // Eind
                                        columns.RelativeColumn(1); // Duur
                                    });
                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("#").Bold();
                                        header.Cell().Element(CellStyle).Text("Locatie").Bold();
                                        header.Cell().Element(CellStyle).Text("Start").Bold();
                                        header.Cell().Element(CellStyle).Text("Einde").Bold();
                                        header.Cell().Element(CellStyle).Text("Duur").Bold();
                                    });
                                    int i = 1;
                                    foreach (var session in sessions)
                                    {
                                        table.Cell().Element(CellStyle).Text(i.ToString());
                                        table.Cell().Element(CellStyle).Text(session.ClimbLocation?.Name ?? "-");
                                        table.Cell().Element(CellStyle).Text(session.StartSession?.ToString("dd/MM/yyyy HH:mm") ?? "-");
                                        table.Cell().Element(CellStyle).Text(session.EndSession?.ToString("dd/MM/yyyy HH:mm") ?? "-");
                                        var duration = (session.EndSession.HasValue && session.StartSession.HasValue)
                                            ? (session.EndSession.Value - session.StartSession.Value)
                                            : (TimeSpan?)null;
                                        table.Cell().Element(CellStyle).Text(duration.HasValue ? $"{(int)duration.Value.TotalMinutes} min" : "-");
                                        i++;
                                    }
                                });
                            }
                            col.Item().PaddingTop(20).Text("Blijf klimmen, blijf groeien! 🧗‍♂️").FontSize(14).FontColor(Colors.Green.Darken2).Italic();
                        });
                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Elevate Jaaroverzicht").FontSize(10).FontColor(Colors.Grey.Darken2);
                            x.Span("  |  Pagina ").FontSize(10).FontColor(Colors.Grey.Darken2);
                            x.CurrentPageNumber().FontSize(10).FontColor(Colors.Grey.Darken2);
                            x.Span(" van ").FontSize(10).FontColor(Colors.Grey.Darken2);
                            x.TotalPages().FontSize(10).FontColor(Colors.Grey.Darken2);
                        });
                    });
                });

                using var stream = new MemoryStream();
                document.GeneratePdf(stream);
                stream.Position = 0;
                return File(stream.ToArray(), "application/pdf", $"jaaroverzicht_{DateTime.Now:yyyy}.pdf");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fout bij genereren PDF: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private IContainer CellStyle(IContainer container)
            => container.PaddingVertical(2).PaddingHorizontal(4).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
    }
}
