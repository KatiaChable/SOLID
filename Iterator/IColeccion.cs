public interface IColeccion<T>
{
    IIterador<T> CrearIterador();
    IIterador<T> CrearIteradorInverso();
}
