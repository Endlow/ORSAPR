using System;

using Kompas6API5;

namespace SupportApp
{
    /// <summary>
    /// Запускает и удерживает COM-объект КОМПАС-3D. Отвечает только за
    /// подключение к приложению и не содержит геометрических операций.
    /// </summary>
    public class KompasLauncher : IDisposable
    {
        /// <summary>Ссылка на полученный COM-объект КОМПАС-3D.</summary>
        private KompasObject _kompas;

        /// <summary>Возвращает полученный COM-объект КОМПАС-3D.</summary>
        public KompasObject Kompas => _kompas;

        /// <summary>Показывает, получена ли ссылка на COM-объект.</summary>
        public bool IsConnected => _kompas != null;

        /// <summary>Получает COM-объект КОМПАС-3D и делает окно видимым.</summary>
        public void ConnectOrStart()
        {
            if (IsConnected)
            {
                return;
            }

            var type = Type.GetTypeFromProgID("KOMPAS.Application.5");
            if (type == null)
            {
                throw new BuildException("КОМПАС-3D не установлен " +
                    "или COM-сервер не зарегистрирован.");
            }

            try
            {
                _kompas = (KompasObject)Activator.CreateInstance(type);
                _kompas.Visible = true;
            }
            catch (Exception ex)
            {
                _kompas = null;
                throw new BuildException("Не удалось запустить КОМПАС-3D.",
                    ex);
            }
        }

        /// <summary>Сбрасывает ссылку на COM-объект без завершения приложения.</summary>
        public void Disconnect()
        {
            _kompas = null;
        }

        /// <summary>Сбрасывает ссылку на COM-объект.</summary>
        public void Dispose()
        {
            Disconnect();
        }
    }
}
