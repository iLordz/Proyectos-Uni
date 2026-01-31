<?php
// Verifica si el formulario fue enviado
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    // Recoge y limpia los datos del formulario
    $nombre = limpiar_dato($_POST["nombre"]);
    $email = limpiar_dato($_POST["email"]);

    // Valida el nombre
    if (empty($nombre)) {
        die("El nombre es requerido.");
    } else if (!preg_match("/^[a-zA-Z-' ]*$/",$nombre)) {
        die("Solo letras y espacios blancos permitidos en el nombre.");
    }

    // Valida el email
    if (empty($email)) {
        die("El email es requerido.");
    } else if (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
        die("Formato de email inválido.");
    }

    // Procesa los datos aquí (ej. guardar en la base de datos, enviar un correo electrónico, etc.)
    echo "Nombre: " . $nombre . "<br>";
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