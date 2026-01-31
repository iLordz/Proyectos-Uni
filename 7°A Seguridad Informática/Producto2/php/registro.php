<?php
session_start(); // Iniciar la sesión si aún no se ha iniciado
include("Conexion.php");

if ($_SERVER['REQUEST_METHOD'] == 'POST') {
    $Nombre = $_POST['Nombre'];
    $Correo = $_POST['Correo'];
    $contraseña = $_POST['contraseña'];
    $confi_contraseña = $_POST['confi_contraseña'];

    // Validación de datos (puedes agregar tus propias reglas de validación)
    if (empty($Nombre) || empty($Correo) || empty($contraseña) || empty($confi_contraseña)) {
        echo "Por favor, complete todos los campos del formulario.";
        exit;
    }

    // Verificar si las contraseñas coinciden
    if ($contraseña !== $confi_contraseña) {
        echo "<script>alert('Las contraseñas no coinciden');</script>";
        echo "<script>window.location.href = '../registro.php';</script>";
        exit;
    }

    // Hashear la contraseña antes de guardarla en la base de datos
    $contraseña = password_hash($contraseña, PASSWORD_DEFAULT);

    // Insertar los datos en la base de datos utilizando una sentencia preparada
    $insertar = "INSERT INTO registro (Nombre, Correo, contraseña) VALUES (?, ?, ?)";

    $stmt = mysqli_prepare($conexion, $insertar);
    mysqli_stmt_bind_param($stmt, "sss", $Nombre, $Correo, $contraseña);

    if (mysqli_stmt_execute($stmt)) {
        // Registro exitoso, redirigir a la página de registro
        $_SESSION['registro_exitoso'] = true;
        header("Location: ../index.php");
        exit;
    } else {
        // Error en la inserción
        echo "Error al insertar los datos: " . mysqli_error($conexion);
    }

    
}
?>
