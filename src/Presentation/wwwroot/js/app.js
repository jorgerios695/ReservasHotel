/* =================================================================
   app.js — PruebaTecnica
   Dependencias externas: Notyf 3, SweetAlert2 11
   Propio: AppModal, FormValidator
================================================================= */


/* -----------------------------------------------------------------
   AppModal
   Los modales son divs .cshtml con id="modal-xxx".
   JS solo busca el elemento y cambia clases CSS para animar.

   Estructura esperada en Razor:
     <div id="modal-xxx" class="app-modal ...">
       <div class="app-modal-panel ...">
         ...
         <button data-modal-close>×</button>
       </div>
     </div>

   Apertura:  data-modal-open="modal-xxx"  o  AppModal.open('modal-xxx')
   Cierre:    data-modal-close              o  AppModal.close()
----------------------------------------------------------------- */
const AppModal = (() => {
    let _active = null;

    function open(idOrEl) {
        const modal = typeof idOrEl === 'string'
            ? document.getElementById(idOrEl)
            : idOrEl;

        if (!modal || !modal.classList.contains('app-modal')) return;

        // Cierra el modal activo anterior sin esperar animación
        if (_active && _active !== modal) _hide(_active);

        _active = modal;
        document.body.classList.add('overflow-hidden');

        // 1. Muestra el overlay (fondo oscuro)
        modal.classList.remove('opacity-0', 'pointer-events-none');
        modal.classList.add('opacity-100', 'pointer-events-auto');

        // 2. Anima el panel (scale + opacity) en el siguiente frame
        const panel = modal.querySelector('.app-modal-panel');
        if (panel) {
            requestAnimationFrame(() => requestAnimationFrame(() => {
                panel.classList.remove('scale-95', 'opacity-0');
                panel.classList.add('scale-100', 'opacity-100');
            }));
        }
    }

    function close(idOrEl) {
        const modal = idOrEl
            ? (typeof idOrEl === 'string' ? document.getElementById(idOrEl) : idOrEl)
            : _active;

        if (modal) _hide(modal);
    }

    function _hide(modal) {
        const panel = modal.querySelector('.app-modal-panel');
        if (panel) {
            panel.classList.remove('scale-100', 'opacity-100');
            panel.classList.add('scale-95', 'opacity-0');
        }

        modal.classList.remove('opacity-100', 'pointer-events-auto');
        modal.classList.add('opacity-0', 'pointer-events-none');

        if (_active === modal) {
            _active = null;
            document.body.classList.remove('overflow-hidden');
        }
    }

    function init() {
        document.addEventListener('click', e => {
            // Abrir modal por data-modal-open
            const opener = e.target.closest('[data-modal-open]');
            if (opener) {
                e.preventDefault();
                open(opener.dataset.modalOpen);
                return;
            }

            // Cerrar por data-modal-close (botón X o Cancelar dentro del modal)
            const closer = e.target.closest('[data-modal-close]');
            if (closer) {
                const parent = closer.closest('.app-modal');
                close(parent || _active);
                return;
            }

            // Cerrar al hacer click en el backdrop (el .app-modal directamente, no el panel)
            if (e.target.classList.contains('app-modal')) {
                close(e.target);
            }
        });

        // Cerrar con ESC
        document.addEventListener('keydown', e => {
            if (e.key === 'Escape' && _active) close();
        });
    }

    return { open, close, init };
})();


/* -----------------------------------------------------------------
   FormValidator — HTML5 Constraint Validation API
   Activa en forms con [data-validate].
   Muestra errores en <span data-valmsg-for="campo">.
   Soporta data-equalto="#otherId" para confirmar contraseñas.
----------------------------------------------------------------- */
const FormValidator = (() => {
    const MSG = {
        required:  ()  => 'Este campo es obligatorio.',
        email:     ()  => 'Ingresa un correo electrónico válido.',
        tooShort:  n   => `Mínimo ${n} caracteres.`,
        tooLong:   n   => `Máximo ${n} caracteres.`,
        underflow: n   => `El valor mínimo es ${n}.`,
        overflow:  n   => `El valor máximo es ${n}.`,
        badInput:  ()  => 'Ingresa un valor válido.',
        equalto:   ()  => 'Las contraseñas no coinciden.',
    };

    function getMessage(field, form) {
        const v = field.validity;
        if (v.valid) {
            if (field.dataset.equalto) {
                const other = form.querySelector(field.dataset.equalto);
                if (other && field.value !== other.value) return MSG.equalto();
            }
            return null;
        }
        if (v.valueMissing)   return MSG.required();
        if (v.typeMismatch)   return field.type === 'email' ? MSG.email() : MSG.badInput();
        if (v.tooShort)       return MSG.tooShort(field.minLength);
        if (v.tooLong)        return MSG.tooLong(field.maxLength);
        if (v.rangeUnderflow) return MSG.underflow(field.min);
        if (v.rangeOverflow)  return MSG.overflow(field.max);
        if (v.badInput)       return MSG.badInput();
        return field.validationMessage;
    }

    function span(field) {
        const name = field.getAttribute('name');
        return name ? document.querySelector(`[data-valmsg-for="${name}"]`) : null;
    }

    function setError(field, msg) {
        field.classList.replace('border-gray-300', 'border-red-500');
        const s = span(field);
        if (s) s.textContent = msg;
    }

    function clearError(field) {
        field.classList.replace('border-red-500', 'border-gray-300');
        const s = span(field);
        if (s) s.textContent = '';
    }

    function validateAll(form) {
        let first = null;
        let ok    = true;
        form.querySelectorAll('input:not([type="hidden"]), textarea, select').forEach(f => {
            clearError(f);
            const err = getMessage(f, form);
            if (err) { setError(f, err); if (!first) first = f; ok = false; }
        });
        if (first) first.focus();
        return ok;
    }

    function init() {
        document.querySelectorAll('form[data-validate]').forEach(form => {
            form.setAttribute('novalidate', '');
            form.addEventListener('submit', e => { if (!validateAll(form)) e.preventDefault(); });
            form.querySelectorAll('input:not([type="hidden"]), textarea, select').forEach(f => {
                f.addEventListener('blur',  () => { clearError(f); const e = getMessage(f, form); if (e) setError(f, e); });
                f.addEventListener('input', () => { if (f.validity.valid) clearError(f); });
            });
        });
    }

    return { init, validateAll };
})();


/* -----------------------------------------------------------------
   SweetAlert2 — forms con data-confirm
----------------------------------------------------------------- */
function initDeleteForms() {
    document.querySelectorAll('form[data-confirm]').forEach(form => {
        form.addEventListener('submit', async e => {
            e.preventDefault();
            const { isConfirmed } = await Swal.fire({
                title:              form.dataset.confirmTitle || 'Eliminar registro',
                text:               form.dataset.confirm,
                icon:               'warning',
                showCancelButton:   true,
                confirmButtonColor: '#ef4444',
                cancelButtonColor:  '#6b7280',
                confirmButtonText:  form.dataset.confirmBtn  || 'Sí, eliminar',
                cancelButtonText:   'Cancelar',
            });
            if (isConfirmed) form.submit();
        });
    });
}


/* -----------------------------------------------------------------
   Notyf — TempData del servidor
----------------------------------------------------------------- */
function readTempData() {
    const el = document.getElementById('_tempdata');
    if (!el) return;
    const notyf = new Notyf({
        duration: 4000, position: { x: 'right', y: 'top' }, ripple: true, dismissible: true,
        types: [
            { type: 'warning', background: '#f59e0b', icon: { className: 'fas fa-triangle-exclamation', tagName: 'i', color: 'white' } },
            { type: 'info',    background: '#3b82f6', icon: { className: 'fas fa-circle-info',          tagName: 'i', color: 'white' } },
        ],
    });
    if (el.dataset.success) notyf.success(el.dataset.success);
    if (el.dataset.error)   notyf.error(el.dataset.error);
    if (el.dataset.warning) notyf.open({ type: 'warning', message: el.dataset.warning });
    if (el.dataset.info)    notyf.open({ type: 'info',    message: el.dataset.info });
}


/* -----------------------------------------------------------------
   Init
----------------------------------------------------------------- */
document.addEventListener('DOMContentLoaded', () => {
    AppModal.init();
    FormValidator.init();
    initDeleteForms();
    readTempData();
});
