<?php
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $telefono = $_POST["telefono"];
    
    // Valida el número de teléfono
    if (empty($telefono)) {
        die("El número de teléfono es requerido.");
    } else if (!preg_match("/^[0-9]{3}-[0-9]{3}-[0-9]{4}$/", $telefono)) {
        die("Formato de número de teléfono inválido.");
    }
    
    echo "Número de teléfono válido: " . $telefono;
}
?>