import 'dart:io';
import 'package:flutter/material.dart';
import 'package:image_picker/image_picker.dart';
import 'package:wellpets/services/firestore_service.dart';

class PerfilPerro extends StatefulWidget {
  final String userId;
  final String mascotaId;

  const PerfilPerro({super.key, required this.userId, required this.mascotaId});

  @override
  _PerfilPerroState createState() => _PerfilPerroState();
}

class _PerfilPerroState extends State<PerfilPerro> {
  late Future<dynamic> _mascotaData;

  // Mapa local para almacenar las imágenes de las mascotas
  Map<String, File?> _imagenesMascotas = {};

  @override
  void initState() {
    super.initState();
    _mascotaData = widget.mascotaId.isEmpty
        ? FirestoreService().getMascotasByUserId(widget.userId)
        : FirestoreService().getMascotaData(widget.userId, widget.mascotaId);
  }

  // Función para seleccionar una imagen
  Future<void> _seleccionarImagen(String mascotaId) async {
    final pickedImage =
        await ImagePicker().pickImage(source: ImageSource.gallery);
    if (pickedImage != null) {
      setState(() {
        _imagenesMascotas[mascotaId] = File(pickedImage.path);
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Perfil de la Mascota'),
        backgroundColor: const Color.fromARGB(255, 241, 231, 244),
      ),
      body: FutureBuilder<dynamic>(
        future: _mascotaData,
        builder: (context, snapshot) {
          if (snapshot.connectionState == ConnectionState.waiting) {
            return const Center(child: CircularProgressIndicator());
          } else if (snapshot.hasError) {
            print("Error al cargar los datos: ${snapshot.error}");
            return const Center(
                child: Text('Error al cargar los datos de la mascota.'));
          } else if (!snapshot.hasData || snapshot.data!.isEmpty) {
            return const Center(
                child: Text('No se encontraron datos para esta mascota.'));
          }

          var mascotas = widget.mascotaId.isEmpty
              ? snapshot.data as List<Map<String, dynamic>>
              : [snapshot.data as Map<String, dynamic>];

          return ListView.builder(
            itemCount: mascotas.length,
            itemBuilder: (context, index) {
              var mascota = mascotas[index];
              return Card(
                margin: const EdgeInsets.all(10),
                child: InkWell(
                  onTap: () {
                    setState(() {
                      mascota['showDetails'] =
                          !(mascota['showDetails'] ?? false);
                    });
                  },
                  child: Column(
                    children: [
                      ListTile(
                        leading: CircleAvatar(
                          radius: 30,
                          backgroundImage:
                              _imagenesMascotas[mascota['id']] != null
                                  ? FileImage(_imagenesMascotas[mascota['id']]!)
                                      as ImageProvider
                                  : const NetworkImage(
                                      'https://via.placeholder.com/150'),
                        ),
                        title: Text(
                          mascota['nombre'] ?? 'Sin nombre',
                          style: const TextStyle(fontWeight: FontWeight.bold),
                        ),
                        subtitle:
                            Text('Raza: ${mascota['raza'] ?? "Desconocida"}'),
                        trailing: IconButton(
                          icon: Icon(
                            mascota['showDetails'] == true
                                ? Icons.expand_less
                                : Icons.expand_more,
                          ),
                          onPressed: () {
                            setState(() {
                              mascota['showDetails'] =
                                  !(mascota['showDetails'] ?? false);
                            });
                          },
                        ),
                      ),
                      AnimatedContainer(
                        duration: const Duration(milliseconds: 300),
                        curve: Curves.easeInOut,
                        height: mascota['showDetails'] == true ? 300 : 0, // Altura del contenedor cuando está expandido
                        padding: const EdgeInsets.all(16),
                        child: mascota['showDetails'] == true
                            ? SingleChildScrollView(
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  children: [
                                    Center(
                                      child: Stack(
                                        alignment: Alignment.center,
                                        children: [
                                          CircleAvatar(
                                            radius: 50,
                                            backgroundImage: _imagenesMascotas[mascota['id']] != null
                                                ? FileImage(_imagenesMascotas[mascota['id']]!)
                                                    as ImageProvider
                                                : const NetworkImage('https://via.placeholder.com/150'),
                                          ),
                                          if (_imagenesMascotas[mascota['id']] == null)
                                            IconButton(
                                              icon: const Icon(Icons.camera_alt),
                                              onPressed: () => _seleccionarImagen(mascota['id']),
                                            ),
                                        ],
                                      ),
                                    ),
                                    _buildDetailRow('Raza:', mascota['raza'] ?? "Desconocida"),
                                    _buildDetailRow('Edad:', '${mascota['edad'] ?? "N/A"} años'),
                                    _buildDetailRow('Peso:', '${mascota['peso'] ?? "N/A"} kg'),
                                    _buildDetailRow(
                                        'Vacunado:', mascota['vacunado'] == true ? "Sí" : "No"),
                                    const SizedBox(height: 24),
                                    Center(
                                      child: ElevatedButton.icon(
                                        onPressed: () {
                                          // Funcionalidad para editar la mascota
                                        },
                                        icon: const Icon(Icons.edit),
                                        label: const Text('Editar Mascota'),
                                        style: ElevatedButton.styleFrom(
                                          padding: const EdgeInsets.symmetric(
                                              horizontal: 24, vertical: 12),
                                          shape: RoundedRectangleBorder(
                                            borderRadius: BorderRadius.circular(30),
                                          ),
                                        ),
                                      ),
                                    ),
                                  ],
                                ),
                              )
                            : Container(), // Contenedor vacío cuando está cerrado
                      ),
                    ],
                  ),
                ),
              );
            },
          );
        },
      ),
    );
  }

  Widget _buildDetailRow(String label, String value) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 8),
      child: Row(
        children: [
          Text(
            label,
            style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16),
          ),
          const SizedBox(width: 8),
          Expanded(
            child: Text(
              value,
              style: const TextStyle(fontSize: 16),
            ),
          ),
        ],
      ),
    );
  }
}

void perfilMascotaScreen(
    BuildContext context, String userId, String mascotaId) {
  Navigator.push(
    context,
    MaterialPageRoute(
      builder: (context) => PerfilPerro(userId: userId, mascotaId: mascotaId),
    ),
  );
}