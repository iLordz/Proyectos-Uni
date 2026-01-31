<?php
// Verifica si el formulario fue enviado
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    // Recoge y limpia los datos del formulario
    $Buscar = limpiar_dato($_POST["busqueda"]);
    $email = limpiar_dato($_POST["miemail"]);
    $TEl = limpiar_dato($_POST["phone"]);
    $url = limpiar_dato($_POST["myURL"]);

    // Valida el nombre
    if (empty($Buscar)) {
        die("El nombre es requerido.");
    } else if (!preg_match("/^[a-zA-Z0-9 ]*$/", $Buscar)) {
        die("Solo letras, números y espacios permitidos en el nombre.");
    }

    // Valida el email
    if (empty($email)) {
        die("El email es requerido.");
    } else if (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
        die("Formato de email inválido.");
    }

    // Procesa los datos aquí (ej. guardar en la base de datos, enviar un correo electrónico, etc.)
    echo "Nombre: " . $Buscar . "<br>";
    echo "Email: " . $email;
}

// Función para limpiar los datos del formulario
function limpiar_dato($dato) {
    $dato = trim($dato);
    $dato = stripslashes($dato);
    $dato = htmlspecialchars($dato);
    return $dato;
}
?>
 