CREATE DATABASE SistemaFacturacionDB;
GO

USE SistemaFacturacionDB;
GO

CREATE TABLE Cliente
(
    id_cliente INT PRIMARY KEY IDENTITY(1,1),

    nombre VARCHAR(100) NOT NULL,

    apellido VARCHAR(100) NOT NULL,

    telefono VARCHAR(20),

    email VARCHAR(100)
);
GO


CREATE TABLE Empleado
(
    id_empleado INT PRIMARY KEY IDENTITY(1,1),

    nombre VARCHAR(100) NOT NULL,

    apellido VARCHAR(100) NOT NULL,

    cargo VARCHAR(50),

    telefono VARCHAR(20)
);
GO


CREATE TABLE Usuario
(
    id_usuario INT PRIMARY KEY IDENTITY(1,1),

    username VARCHAR(50) UNIQUE NOT NULL,

    password VARCHAR(255) NOT NULL,

    rol VARCHAR(20) NOT NULL,

    id_empleado INT UNIQUE,

    FOREIGN KEY (id_empleado)
    REFERENCES Empleado(id_empleado)
);
GO


CREATE TABLE Mesa
(
    id_mesa INT PRIMARY KEY IDENTITY(1,1),

    numero_mesa INT NOT NULL,

    capacidad INT NOT NULL,

    estado VARCHAR(20)
);
GO


CREATE TABLE Delivery
(
    id_delivery INT PRIMARY KEY IDENTITY(1,1),

    direccion VARCHAR(255),

    referencia VARCHAR(255),

    telefono VARCHAR(20),

    costo_envio DECIMAL(10,2),

    estado VARCHAR(20)
);
GO


CREATE TABLE Factura
(
    id_factura INT PRIMARY KEY IDENTITY(1,1),

    numero_factura VARCHAR(50) UNIQUE NOT NULL,

    fecha DATE NOT NULL,

    hora TIME NOT NULL,

    subtotal DECIMAL(10,2),

    impuesto DECIMAL(10,2),

    total DECIMAL(10,2),

    id_cliente INT NOT NULL,

    id_empleado_mesero INT NOT NULL,

    id_usuario INT NOT NULL,

    id_mesa INT NOT NULL,

    id_delivery INT NULL,

    FOREIGN KEY (id_cliente)
    REFERENCES Cliente(id_cliente),

    FOREIGN KEY (id_empleado_mesero)
    REFERENCES Empleado(id_empleado),

    FOREIGN KEY (id_usuario)
    REFERENCES Usuario(id_usuario),

    FOREIGN KEY (id_mesa)
    REFERENCES Mesa(id_mesa),

    FOREIGN KEY (id_delivery)
    REFERENCES Delivery(id_delivery)
);
GO


CREATE TABLE Categoria
(
    id_categoria INT PRIMARY KEY IDENTITY(1,1),

    nombre_categoria VARCHAR(100) NOT NULL,

    descripcion VARCHAR(255)
);
GO


CREATE TABLE Producto
(
    id_producto INT PRIMARY KEY IDENTITY(1,1),

    nombre_producto VARCHAR(100) NOT NULL,

    descripcion VARCHAR(255),

    precio_venta DECIMAL(10,2),

    stock_actual INT,

    activo BIT DEFAULT 1,

    id_categoria INT NOT NULL,

    FOREIGN KEY (id_categoria)
    REFERENCES Categoria(id_categoria)
);
GO

CREATE TABLE Combo
(
    id_combo INT PRIMARY KEY IDENTITY(1,1),

    nombre_combo VARCHAR(100) NOT NULL,

    precio_combo DECIMAL(10,2),

    descripcion VARCHAR(255),

    activo BIT DEFAULT 1
);
GO


CREATE TABLE Detalle_Factura
(
    id_detalle INT PRIMARY KEY IDENTITY(1,1),

    cantidad INT NOT NULL,

    precio_unitario DECIMAL(10,2),

    subtotal DECIMAL(10,2),

    id_factura INT NOT NULL,

    id_producto INT NULL,

    id_combo INT NULL,

    FOREIGN KEY (id_factura)
    REFERENCES Factura(id_factura),

    FOREIGN KEY (id_producto)
    REFERENCES Producto(id_producto),

    FOREIGN KEY (id_combo)
    REFERENCES Combo(id_combo)
);
GO


CREATE TABLE Pago
(
    id_pago INT PRIMARY KEY IDENTITY(1,1),

    tipo_pago VARCHAR(50),

    monto DECIMAL(10,2),

    id_detalle INT NOT NULL,

    FOREIGN KEY (id_detalle)
    REFERENCES Detalle_Factura(id_detalle)
);
GO


CREATE TABLE Inventario
(
    id_inventario INT PRIMARY KEY IDENTITY(1,1),

    cantidad INT,

    costo_unitario DECIMAL(10,2),

    fecha_ingreso DATE,

    fecha_vencimiento DATE,

    id_producto INT NOT NULL,

    FOREIGN KEY (id_producto)
    REFERENCES Producto(id_producto)
);
GO


CREATE TABLE Promocion
(
    id_promocion INT PRIMARY KEY IDENTITY(1,1),

    nombre_promocion VARCHAR(100),

    descripcion VARCHAR(255),

    tipo VARCHAR(50),

    valor DECIMAL(10,2),

    fecha_inicio DATE,

    fecha_fin DATE,

    activa BIT DEFAULT 1
);
GO


CREATE TABLE Detalle_Promocion
(
    id_detalle_promocion INT PRIMARY KEY IDENTITY(1,1),

    id_promocion INT NOT NULL,

    id_producto INT NULL,

    id_combo INT NULL,

    FOREIGN KEY (id_promocion)
    REFERENCES Promocion(id_promocion),

    FOREIGN KEY (id_producto)
    REFERENCES Producto(id_producto),

    FOREIGN KEY (id_combo)
    REFERENCES Combo(id_combo)
);
GO


CREATE TABLE Caja
(
    id_caja INT PRIMARY KEY IDENTITY(1,1),

    fecha_apertura DATETIME,

    fecha_cierre DATETIME NULL,

    monto_inicial DECIMAL(10,2),

    monto_final DECIMAL(10,2),

    estado VARCHAR(20),

    id_usuario_apertura INT NOT NULL,

    id_usuario_cierre INT NULL,

    FOREIGN KEY (id_usuario_apertura)
    REFERENCES Usuario(id_usuario),

    FOREIGN KEY (id_usuario_cierre)
    REFERENCES Usuario(id_usuario)
);
GO


CREATE TABLE Movimiento_Caja
(
    id_movimiento INT PRIMARY KEY IDENTITY(1,1),

    tipo_movimiento VARCHAR(50),

    concepto VARCHAR(255),

    monto DECIMAL(10,2),

    fecha_hora DATETIME DEFAULT GETDATE(),

    id_caja INT NOT NULL,

    FOREIGN KEY (id_caja)
    REFERENCES Caja(id_caja)
);
GO