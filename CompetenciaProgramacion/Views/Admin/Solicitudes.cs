using Azure;
using CompetenciaProgramacion.Models;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Threading;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

@model List<AdministracionViewModel>
@{
    ViewData["Title"] = "Solicitudes de Participantes";
}

< h1 class= "mb-4" > @ViewData["Title"] </ h1 >

< div class= "table-responsive" >
    < table class= "table table-striped table-hover" id = "solicitudesTable" >
        < thead class= "table-dark" >
            < tr >
                < th > Fecha </ th >
                < th > Nombre </ th >
                < th > Correo </ th >
                < th > Carrera </ th >
                < th > Teléfono </ th >
                < th > Estado </ th >
                < th > Acciones </ th >
            </ tr >
        </ thead >
        < tbody >
            @foreach(var item in Model)
            {
                < tr >
                    < td > @item.FechaRegistro.ToString("dd/MM/yyyy") </ td >
                    < td > @item.NombreCompleto </ td >
                    < td > @item.Email </ td >
                    < td > @item.Carrera </ td >
                    < td > @item.Telefono </ td >
                    < td >
                        @{
        string badgeClass = item.Estado == EstadoSolicitud.Aprobado ? "bg-success" :
                             item.Estado == EstadoSolicitud.Rechazado ? "bg-danger" : "bg-warning";
    }
                        < span class= "badge @badgeClass" > @item.Estado </ span >
                    </ td >
                    < td >
                        < button class= "btn btn-sm btn-primary" onclick = "verDetalle('@item.Id')" >
                            < i class= "bi bi-eye" ></ i > Ver
                        </ button >
                        @if(item.Estado == EstadoSolicitud.Pendiente)
                        {
                            < button class= "btn btn-sm btn-success" onclick = "cambiarEstado('@item.Id', 'Aprobado')" >
                                < i class= "bi bi-check-circle" ></ i > Aprobar
                            </ button >
                            < button class= "btn btn-sm btn-danger" onclick = "cambiarEstado('@item.Id', 'Rechazado')" >
                                < i class= "bi bi-x-circle" ></ i > Rechazar
                            </ button >
                        }
                    </ td >
                </ tr >
            }
        </ tbody >
    </ table >
</ div >

< !--Modal para comentarios -->
<div class= "modal fade" id = "comentarioModal" tabindex = "-1" >
    < div class= "modal-dialog" >
        < div class= "modal-content" >
            < div class= "modal-header" >
                < h5 class= "modal-title" > Cambiar Estado </ h5 >
                < button type = "button" class= "btn-close" data - bs - dismiss = "modal" ></ button >
            </ div >
            < div class= "modal-body" >
                < input type = "hidden" id = "usuarioId" />
                < input type = "hidden" id = "nuevoEstado" />
                < div class= "form-group" >
                    < label for= "comentario" > Comentario(opcional):</ label >
                    < textarea class= "form-control" id = "comentario" rows = "3" ></ textarea >
                </ div >
            </ div >
            < div class= "modal-footer" >
                < button type = "button" class= "btn btn-secondary" data - bs - dismiss = "modal" > Cancelar </ button >
                < button type = "button" class= "btn btn-primary" onclick = "confirmarCambioEstado()" > Confirmar </ button >
            </ div >
        </ div >
    </ div >
</ div >

@section Scripts {
    <script>
        var usuarioId, nuevoEstado;

function cambiarEstado(id, estado)
{
    usuarioId = id;
    nuevoEstado = estado;
            $('#usuarioId').val(id);
            $('#nuevoEstado').val(estado);
            $('#comentario').val('');
            $('#comentarioModal').modal('show');
}

function confirmarCambioEstado()
{
    var comentario = $('#comentario').val();
            
            $.ajax({
    url: '@Url.Action("CambiarEstado", "Admin")',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify({
        usuarioId: usuarioId,
                    nuevoEstado: nuevoEstado,
                    comentario: comentario
                }),
                success: function(response) {
            if (response.success)
            {
                alert(response.message);
                location.reload();
            }
            else
            {
                alert('Error: ' + response.message);
            }
        },
                error: function() {
            alert('Error al procesar la solicitud');
        }
    });
}

function verDetalle(id)
{
    window.location.href = '@Url.Action("Detalle", "Admin")/' + id;
}
    </ script >
}