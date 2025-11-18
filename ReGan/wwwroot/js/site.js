// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function clickCalcButton(button) {
    document.getElementById("calculator-input").value += button.textContent;
}

function clickCalcClear() {
    document.getElementById("calculator-input").value = "";
    document.getElementById("calculator-output").value = "";
}

function clickCalcBackspace() {
    document.getElementById("calculator-input").value = document.getElementById("calculator-input").value.slice(0, -1);
}
