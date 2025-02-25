import Drag from "../../BootstrapBlazor/modules/drag.js"

export function init(id) {
    const el = document.getElementById(id);
    if (el === null) {
        return
    }

    const section = document.querySelector('.layout');
    const bar = el.querySelector('.layout-sidebar-body');
    let originX = 0;
    let width = 0;
    Drag.drag(bar,
        e => {
            bar.classList.add('drag');
            originX = e.clientX || e.touches[0].clientX;
            width = parseInt(getComputedStyle(section).getPropertyValue('--bb-layout-sidebar-width'))
        },
        e => {
            const eventX = e.clientX || (e.touches.length > 0 && e.touches[0].clientX)
            const moveX = eventX - originX
            const newWidth = width + moveX
            if (newWidth >= 250 && newWidth <= 380) {
                section.style.setProperty('--bb-layout-sidebar-width', `${newWidth}px`)
            }
            else {
                return;
            }
        },
        e => {
            bar.classList.remove('drag')
        }
    )
}

export function dispose(id) {
    const el = document.getElementById(id);
    const bar = el.querySelector('.layout-sidebar-body');
    if (bar) {
        Drag.dispose(bar);
    }
}
