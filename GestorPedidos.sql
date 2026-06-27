create database GestionPedidos;
go

use GestionPedidos;
go

create table Clientes(
	ClientesId int identity(1,1) primary key,
	Nombre varchar(100),
	Ciudad varchar(100),
	Estatus bit,
);
go

create table Pedidos(
	PedidoId int identity(1,1) primary key,
	Fecha smalldatetime,
	Total decimal(16,2),
	Descripcion varchar(500),
	ClientesId int,

	constraint FK_Pedidos_Clientes
		foreign key (ClientesId) references Clientes(ClientesId)
);
go

-- SP's para la tabla de pedidos
-- SP para obtener pedidos
create or alter procedure obtener_pedidos
as
	begin
		select p.PedidoId, p.Fecha, p.Total, p.Descripcion, p.ClientesId, c.Nombre, c.Ciudad, c.Estatus from Pedidos p 
		inner join Clientes c
		on p.ClientesId = c.ClientesId;
end;
go

-- SP para obtener pedido por ID
create or alter procedure obtener_pedido_por_id
@PedidoId int
as
	begin
		select p.PedidoId, p.Fecha, p.Total, p.Descripcion, p.ClientesId, c.Nombre, c.Ciudad, c.Estatus from Pedidos p 
		inner join Clientes c
		on p.ClientesId = c.ClientesId
		where PedidoId = @PedidoId
end;
go

-- SP para agregar pedido
create or alter procedure agregar_pedido
@fecha smalldatetime,
@total decimal(16,2),
@descripcion varchar(500),
@clientesId int
as
	begin
		insert into Pedidos(Fecha, Total, Descripcion, ClientesId)
		values(@fecha, @total, @descripcion, @clientesId);
end;
go

-- SP para editar pedido
create or alter procedure editar_pedido
@PedidoId int,
@fecha smalldatetime,
@total decimal(16,2),
@descripcion varchar(500),
@clientesId int
as
	begin
		update Pedidos
		set
			Fecha = @fecha,
			Total = @total,
			Descripcion = @descripcion,
			ClientesId = @clientesId
		where
			PedidoId = @PedidoId
    end;
go

-- SP para eliminar pedido
create or alter procedure eliminar_pedido
@PedidoID int
as
	begin
		delete from Pedidos
		where PedidoId = @PedidoID;
    end;
go

-- SP para buscar pedido
create or alter procedure buscar_pedido
@busqueda varchar(500)
as
	begin
		select p.PedidoId, p.Fecha, p.Total, p.Descripcion, p.ClientesId, c.Nombre, c.Ciudad, c.Estatus from Pedidos p 
		inner join Clientes c
		on p.ClientesId = c.ClientesId
		where p.Descripcion like '%' + @busqueda + '%' or c.Nombre like '%' + @busqueda + '%';
    end;
go

-- SP para generar reporte de pedidos
create or alter procedure generar_reporte
@fechaInicial smalldatetime,
@fechaFinal smalldatetime
as
	begin
		select p.PedidoId, p.Fecha, p.Total, p.Descripcion, p.ClientesId, c.Nombre, c.Ciudad, c.Estatus from Pedidos p 
		inner join Clientes c
		on p.ClientesId = c.ClientesId
		where Fecha between @fechaInicial and @fechaFinal;
	end;
go

-- SP's para la tabla de clientes
-- SP para obtener clientes
create or alter procedure obtener_clientes
as
	begin
		select * from Clientes;
    end;
go

-- SP para obtener cliente por ID
create or alter procedure obtener_cliente_por_id
@clientesId int
as
	begin
		select * from Clientes 
		where ClientesId = @clientesId
    end;
go

-- SP para agregar cliente
create or alter procedure agregar_cliente
@nombre varchar(100),
@ciudad varchar(100),
@estatus bit
as
	begin
		insert into Clientes
		values(@nombre, @ciudad, @estatus);
    end;
go

-- SP para editar cliente
create or alter procedure editar_cliente
@clientesId int,
@nombre varchar(50),
@ciudad varchar(50),
@estatus bit
as
	begin
		update Clientes
		set
			Nombre = @nombre,
			Ciudad = @ciudad,
			Estatus = @estatus
		where
			ClientesId = @clientesId
    end;
go


-- SP para buscar cliente
create or alter procedure buscar_cliente
@busqueda varchar(500)
as
	begin
		select * from Clientes
		where Clientes.Nombre like '%' + @busqueda + '%' or Clientes.Ciudad like '%' + @busqueda + '%';
    end;
go