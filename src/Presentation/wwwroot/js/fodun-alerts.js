/* =================================================================
   fodun-alerts.js
   - Toasts de éxito / error desde TempData del servidor
   - Modal de confirmación para cancelaciones
   - Alertas informativas reutilizables
================================================================= */

// ── Configuración base del Toast ─────────────────────────────────
const FodunToast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 4000,
    timerProgressBar: true,
    didOpen: function (toast) {
        toast.addEventListener('mouseenter', Swal.stopTimer);
        toast.addEventListener('mouseleave', Swal.resumeTimer);
    }
});

// ── Leer alertas desde TempData (elemento #__alerts) ─────────────
document.addEventListener('DOMContentLoaded', function () {

    var el = document.getElementById('__alerts');
    if (el) {
        var successMsg = el.dataset.success;
        var errorMsg   = el.dataset.error;

        if (successMsg) {
            FodunToast.fire({
                icon: 'success',
                title: successMsg
            });
        }
        if (errorMsg) {
            FodunToast.fire({
                icon: 'error',
                title: errorMsg,
                timer: 6000
            });
        }
    }

    // ── Confirmación antes de cancelar reserva ────────────────────
    document.querySelectorAll('.form-confirm-cancel').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            e.preventDefault();
            var self = this;
            Swal.fire({
                title: '¿Cancelar reserva?',
                text: 'Esta acción no se puede deshacer. La reserva quedará en estado Cancelada.',
                icon: 'warning',
                iconColor: '#8B0000',
                showCancelButton: true,
                confirmButtonColor: '#8B0000',
                cancelButtonColor: '#6c757d',
                confirmButtonText: '<i class="fas fa-times-circle me-1"></i> Sí, cancelar',
                cancelButtonText: 'No, mantener',
                reverseButtons: true,
                focusCancel: true
            }).then(function (result) {
                if (result.isConfirmed) {
                    self.submit();
                }
            });
        });
    });

    // ── Alertas informativas para formularios de disponibilidad ───
    document.querySelectorAll('.form-info-submit').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            var fechaInicio = form.querySelector('[name="fechaInicio"]');
            var fechaFin    = form.querySelector('[name="fechaFin"]');

            if (fechaInicio && fechaFin && fechaInicio.value && fechaFin.value) {
                if (new Date(fechaFin.value) <= new Date(fechaInicio.value)) {
                    e.preventDefault();
                    Swal.fire({
                        icon: 'warning',
                        title: 'Fechas inválidas',
                        text: 'La fecha de salida debe ser posterior a la fecha de llegada.',
                        confirmButtonColor: '#8B0000'
                    });
                }
            }
        });
    });
});

// ── API global para usar desde cualquier vista ────────────────────
var FodunAlert = {

    success: function (mensaje, titulo) {
        FodunToast.fire({
            icon: 'success',
            title: titulo || mensaje,
            text: titulo ? mensaje : undefined
        });
    },

    error: function (mensaje, titulo) {
        Swal.fire({
            icon: 'error',
            title: titulo || 'Error',
            text: mensaje,
            confirmButtonColor: '#8B0000'
        });
    },

    info: function (mensaje, titulo) {
        Swal.fire({
            icon: 'info',
            title: titulo || 'Información',
            text: mensaje,
            confirmButtonColor: '#8B0000'
        });
    },

    warning: function (mensaje, titulo) {
        Swal.fire({
            icon: 'warning',
            title: titulo || 'Advertencia',
            text: mensaje,
            confirmButtonColor: '#8B0000'
        });
    },

    confirm: function (opciones) {
        return Swal.fire({
            title:               opciones.titulo   || '¿Está seguro?',
            text:                opciones.texto    || '',
            icon:                opciones.icono    || 'question',
            iconColor:           '#8B0000',
            showCancelButton:    true,
            confirmButtonColor:  '#8B0000',
            cancelButtonColor:   '#6c757d',
            confirmButtonText:   opciones.confirmar || 'Sí, continuar',
            cancelButtonText:    opciones.cancelar  || 'Cancelar',
            reverseButtons:      true,
            focusCancel:         true
        });
    }
};
