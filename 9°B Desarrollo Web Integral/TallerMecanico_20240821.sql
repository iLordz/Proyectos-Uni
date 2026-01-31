-- MariaDB dump 10.19  Distrib 10.4.21-MariaDB, for Win64 (AMD64)
--
-- Host: 127.0.0.1    Database: tallermecanico2
-- ------------------------------------------------------
-- Server version	10.4.21-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `asignaciontecnico`
--

DROP TABLE IF EXISTS `asignaciontecnico`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `asignaciontecnico` (
  `idAsignacion` int(11) NOT NULL AUTO_INCREMENT,
  `autocliente` int(11) NOT NULL,
  `tecnico` int(11) NOT NULL,
  `extra` varchar(150) DEFAULT NULL,
  PRIMARY KEY (`idAsignacion`),
  KEY `tecnicotrabajo_idx` (`tecnico`),
  KEY `autotecnico_idx` (`autocliente`),
  CONSTRAINT `autotecnico` FOREIGN KEY (`autocliente`) REFERENCES `entradaauto` (`idEntradaAuto`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `tecnicotrabajo` FOREIGN KEY (`tecnico`) REFERENCES `tecnico` (`idTecnico`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `asignaciontecnico`
--

LOCK TABLES `asignaciontecnico` WRITE;
/*!40000 ALTER TABLE `asignaciontecnico` DISABLE KEYS */;
/*!40000 ALTER TABLE `asignaciontecnico` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `automovil`
--

DROP TABLE IF EXISTS `automovil`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `automovil` (
  `Id_Auto` int(11) NOT NULL AUTO_INCREMENT,
  `Modelo` varchar(110) DEFAULT NULL,
  `marca` int(11) NOT NULL,
  `año` int(11) NOT NULL,
  `color` varchar(100) DEFAULT NULL,
  `placas` varchar(15) DEFAULT NULL,
  `estado` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`Id_Auto`),
  KEY `FK_marcaAutomovil_idx` (`marca`),
  CONSTRAINT `FK_marcaAutomovil` FOREIGN KEY (`marca`) REFERENCES `marca` (`Id_marca`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `automovil`
--

LOCK TABLES `automovil` WRITE;
/*!40000 ALTER TABLE `automovil` DISABLE KEYS */;
INSERT INTO `automovil` VALUES (1,'Jetta',2,2020,'Blanci','HTM5678Z','Puebla'),(2,'Golf',2,2017,'Azul','YTR8754','Puebla');
/*!40000 ALTER TABLE `automovil` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `cliente`
--

DROP TABLE IF EXISTS `cliente`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `cliente` (
  `Id_Cliente` int(11) NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `App` varchar(100) NOT NULL,
  `Apm` varchar(100) DEFAULT NULL,
  `Celular` varchar(20) NOT NULL,
  `TelOficina` varchar(12) DEFAULT NULL,
  `CorreoPer` varchar(200) DEFAULT NULL,
  `CorreoCorp` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`Id_Cliente`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `cliente`
--

LOCK TABLES `cliente` WRITE;
/*!40000 ALTER TABLE `cliente` DISABLE KEYS */;
INSERT INTO `cliente` VALUES (1,'Guillermo','Sánchez','Flores','2231313',NULL,'memo@gmail.com','memo@utp.com'),(2,'Ashly','Bairan','Ines','5646',NULL,'ashly@gmail.com',NULL),(3,'Juan Carlos','González','Sandoval','3255454','3123213132','juan@gmail.com','juan@utpuebla.edu.mx'),(4,'Luis Gustavo','Reyes','García','323423','33423','gustavo@gmail.com','gustavo@utp.com'),(5,'Oscar','Sánchez','Juárez','3465465','661313','kjhjbkjb','kbn,nb,');
/*!40000 ALTER TABLE `cliente` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `diagnostico`
--

DROP TABLE IF EXISTS `diagnostico`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `diagnostico` (
  `iddiagnostico` int(11) NOT NULL AUTO_INCREMENT,
  `Diagnostico` varchar(350) NOT NULL,
  `Refacciones` varchar(350) DEFAULT NULL,
  `fecha` date NOT NULL,
  `Garantia` varchar(100) DEFAULT NULL,
  `extra` varchar(150) DEFAULT NULL,
  `asignacionid` int(11) NOT NULL,
  PRIMARY KEY (`iddiagnostico`),
  KEY `AsignacionDiagnostico_idx` (`asignacionid`),
  CONSTRAINT `AsignacionDiagnostico` FOREIGN KEY (`asignacionid`) REFERENCES `asignaciontecnico` (`idAsignacion`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `diagnostico`
--

LOCK TABLES `diagnostico` WRITE;
/*!40000 ALTER TABLE `diagnostico` DISABLE KEYS */;
/*!40000 ALTER TABLE `diagnostico` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `entradaauto`
--

DROP TABLE IF EXISTS `entradaauto`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `entradaauto` (
  `idEntradaAuto` int(11) NOT NULL AUTO_INCREMENT,
  `cliente` int(11) NOT NULL,
  `auto` int(11) NOT NULL,
  `fecha` date NOT NULL,
  `Falla` varchar(300) NOT NULL,
  `extra` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`idEntradaAuto`),
  KEY `FK_EntradaAutomovil_idx` (`auto`),
  KEY `FK_EntradaCliente_idx` (`cliente`),
  CONSTRAINT `FK_EntradaAutomovil` FOREIGN KEY (`auto`) REFERENCES `automovil` (`Id_Auto`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `FK_EntradaCliente` FOREIGN KEY (`cliente`) REFERENCES `cliente` (`Id_Cliente`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `entradaauto`
--

LOCK TABLES `entradaauto` WRITE;
/*!40000 ALTER TABLE `entradaauto` DISABLE KEYS */;
INSERT INTO `entradaauto` VALUES (1,2,2,'2024-12-15','',NULL);
/*!40000 ALTER TABLE `entradaauto` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `marca`
--

DROP TABLE IF EXISTS `marca`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `marca` (
  `Id_marca` int(11) NOT NULL AUTO_INCREMENT,
  `Marca` varchar(120) NOT NULL,
  PRIMARY KEY (`Id_marca`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `marca`
--

LOCK TABLES `marca` WRITE;
/*!40000 ALTER TABLE `marca` DISABLE KEYS */;
INSERT INTO `marca` VALUES (1,'Ford'),(2,'VW'),(3,'Audi'),(4,'Toyota'),(5,'Nissan'),(6,'BMW'),(7,'FIAT'),(8,'KIA');
/*!40000 ALTER TABLE `marca` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tecnico`
--

DROP TABLE IF EXISTS `tecnico`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tecnico` (
  `idTecnico` int(11) NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(150) NOT NULL,
  `App` varchar(150) NOT NULL,
  `Apm` varchar(150) NOT NULL,
  `Celular` varchar(20) NOT NULL,
  `Correo` varchar(250) DEFAULT NULL,
  `Especialidad` varchar(250) DEFAULT NULL,
  `extra` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`idTecnico`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tecnico`
--

LOCK TABLES `tecnico` WRITE;
/*!40000 ALTER TABLE `tecnico` DISABLE KEYS */;
/*!40000 ALTER TABLE `tecnico` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2024-08-21 10:55:20
