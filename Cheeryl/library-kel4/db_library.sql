-- Create Database
CREATE DATABASE IF NOT EXISTS db_library;
USE db_library;

-- Tabel User
CREATE TABLE tbl_user (
  id INT AUTO_INCREMENT PRIMARY KEY,
  username VARCHAR(50) UNIQUE,
  password VARCHAR(100),
  nama_lengkap VARCHAR(100),
  role ENUM('Admin','User')
);

-- Insert Admin Default
INSERT INTO tbl_user (username, password, nama_lengkap, role) 
VALUES ('admin', 'admin123', 'Administrator', 'Admin');

-- Insert Sample Users
INSERT INTO tbl_user (username, password, nama_lengkap, role) 
VALUES 
('user1', 'user123', 'Budi Santoso', 'User'),
('user2', 'user123', 'Ani Wijaya', 'User'),
('user3', 'user123', 'Citra Dewi', 'User');

-- Tabel Buku
CREATE TABLE tbl_buku (
  id INT AUTO_INCREMENT PRIMARY KEY,
  judul_buku VARCHAR(150),
  penulis VARCHAR(100),
  kategori VARCHAR(50),
  tahun_terbit INT,
  stok INT DEFAULT 0
);

-- Insert Sample Books
INSERT INTO tbl_buku (judul_buku, penulis, kategori, tahun_terbit, stok) VALUES
('Pemrograman C#', 'John Doe', 'Teknologi', 2020, 10),
('Database MySQL', 'Jane Smith', 'Teknologi', 2019, 8),
('Algoritma Pemrograman', 'Robert Johnson', 'Teknologi', 2021, 15),
('Struktur Data', 'Michael Brown', 'Teknologi', 2018, 12),
('Matematika Diskrit', 'Emily Davis', 'Matematika', 2022, 20);

-- Tabel Peminjaman
CREATE TABLE tbl_peminjaman (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nama_peminjam VARCHAR(100),
  jurusan VARCHAR(100),
  tanggal_pinjam DATE
);

-- Tabel Detail Buku Dipinjam
CREATE TABLE tbl_detail_pinjam (
  id INT AUTO_INCREMENT PRIMARY KEY,
  id_peminjaman INT,
  id_buku INT,
  FOREIGN KEY (id_peminjaman) REFERENCES tbl_peminjaman(id) ON DELETE CASCADE,
  FOREIGN KEY (id_buku) REFERENCES tbl_buku(id) ON DELETE CASCADE
);
