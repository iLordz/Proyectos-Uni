<!doctype html>
<html lang="es">

<head>
  <title>Title</title>
  <!-- Required meta tags -->
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">

  <!-- Bootstrap CSS v5.2.1 -->
  <link rel="stylesheet" href="css/registro.css">
    <link rel="stylesheet" href="css/style.css">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
    <link href="https://getbootstrap.com/docs/5.3/assets/css/docs.css" rel="stylesheet">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css"
        integrity="sha512-iecdLmaskl7CVkqkXNQ/ZH/XLlvWZOJyj7Yy7tcenmpD1ypASozpmT/E0iPtmFIB46ZmdtAc9eNBvH0H/ZpiBw=="
        crossOrigin="anonymous" referrerPolicy="no-referrer">
</head>

<body>
  <header>
    <!-- place navbar here -->
  </header>
  <main>
  <div class="total">

<div class="registro">
    <div class="ola">
        <h3>Registro</h3>
    </div>
    <form action="php/registro.php" method="post">
        <input type="text" name="Nombre" placeholder="Nombre" class="chico" required> <br>
        <input type="text" name="Correo" placeholder="Correo " class="chico" required> <br>
        <input type="password" name="contraseña" placeholder="Contraseña" class="chico" required> <br>
        <input type="password" name="confi_contraseña" placeholder="Confirmar contraseña" class="chico" required> <br>
        <input action="" type="submit" value="Registrar" name="btn_enviar"> <br>
    </form>
</div>
</div>
  </main>
  <footer>
  <section class="footer">
        <div class="container1">
            <div class="row">
                <div class="footer-col">
                    <h4>Creadores</h4>
                    <li>David Gaspar Romero</li>
                    <li>Oscar Armando Escobar Rojas</li>
                </div>
                <div class='footer-col'>
                    <h4>Siguenos</h4>
                    <div class='social-link'>
                        <a href=''><i class="fa-brands fa-facebook fa-2xl"></i></a>
                        <a href=''><i class="fa-brands fa-instagram fa-2xl"></i></a>
                        <a href=''><i class="fa-brands fa-twitter fa-2xl"></i></a>
                        <a href=''><i class="fa-brands fa-discord fa-2xl"></i></a>
                    </div>
                </div>
            </div>
        </div>
    </section>
  </footer>
  <!-- Bootstrap JavaScript Libraries -->
  <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.11.6/dist/umd/popper.min.js"
    integrity="sha384-oBqDVmMz9ATKxIep9tiCxS/Z9fNfEXiDAYTujMAeBAsjFuCZSmKbSSUnQlmh/jp3" crossorigin="anonymous">
  </script>

  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.2.1/dist/js/bootstrap.min.js"
    integrity="sha384-7VPbUDkoPSGFnVtYi0QogXtr74QeVeeIs99Qfg5YCF+TidwNdjvaKZX19NZ/e6oz" crossorigin="anonymous">
  </script>
</body>

</html>