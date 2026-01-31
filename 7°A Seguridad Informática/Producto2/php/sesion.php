<?php
session_start(); // Iniciar la sesión si aún no se ha iniciado
include("Conexion.php");

if ($_SERVER['REQUEST_METHOD'] == 'POST') {
    $Correo = $_POST['Correo'];
    $contraseña = $_POST['contraseña'];

    // Verificar el inicio de sesión en la base de datos
    $buscar_usuario = "SELECT Nombre, Correo, contraseña FROM registro WHERE Correo = ?";
    $stmt = mysqli_prepare($conexion, $buscar_usuario);
    mysqli_stmt_bind_param($stmt, "s", $Correo);
    mysqli_stmt_execute($stmt);
    $resultado = mysqli_stmt_get_result($stmt);

    if ($fila = mysqli_fetch_assoc($resultado)) {
        // Verificar la contraseña con password_verify
        if (password_verify($contraseña, $fila['contraseña'])) {
            // Contraseña válida, iniciar sesión
            $_SESSION['Correo'] = $Correo;
            $_SESSION['Nombre'] = $fila['Nombre'];
            header("Location: panel.php"); // Redirigir al panel de usuario
            exit;
        } else {
            echo '<script>alert("Contraseña incorrecta");</script>';


            header("Location: ../index.php");

        }
    } else {
        echo "Usuario no encontrado";
    }
}
?>
