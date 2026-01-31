// JavaScript para manipular elementos HTML

// Seleccionar un elemento por su ID y cambiar su contenido de texto
const miElemento = document.getElementById('miElementoID');

// Seleccionar un elemento por su clase y cambiar su HTML interno
const miClaseElementos = document.querySelector('.miClase');

// Función para cambiar ambos textos al hacer clic en el botón
document.getElementById('cambiarTextos').addEventListener('click', function() {
  miElemento.textContent = 'Texto cambiado al hacer clic en el botón';
  miClaseElementos.innerHTML = '<em>Texto modificado al hacer clic en el botón</em>';
});

// Función para cambiar el estilo al hacer clic en otro botón
document.addEventListener("DOMContentLoaded", function() {
  const miElemento = document.getElementById('miElementoID');
  const cambiarEstiloBtn = document.getElementById('cambiarEstiloBtn');

  cambiarEstiloBtn.addEventListener('click', function() {
      miElemento.style.color = 'purple';
      miElemento.style.fontSize = '50px';
  });
});
