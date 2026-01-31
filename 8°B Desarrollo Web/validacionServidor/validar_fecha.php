<?php
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $fecha = $_POST["fecha"];
    
    // Valida la fecha
    if (empty($fecha)) {
        die("La fecha es requerida.");
    } else if (!preg_match("/^[0-9]{2}-[0-9]{2}-[0-9]{4}$/", $fecha)) {
        die("Formato de fecha inválido.");
        //mes dia año
    } else if (!checkdate(substr($fecha, 3, 2), substr($fecha, 0, 2),substr($fecha, 6, 4))) {
        die("La fecha no es válida.");
    }
    
    echo "Fecha válida: " . $fecha;
}
?>