
// Función para cambiar ambos textos al hacer clic en el botón
$('#cambiarTextos').click(function() {
  // Cambiar el texto del elemento con ID miElementoID
  $('#miElementoID').text('Texto cambiado al hacer clic en el botón');
  
  // Cambiar el HTML interno del elemento con clase miClase
  $('.miClase').html('<em>Texto modificado al hacer clic en el botón</em>');
});
