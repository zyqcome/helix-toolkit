using HelixToolkit.Wpf.SharpDX;
using SharpDX;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Point = global::SharpDX.Vector2;
using Point3D = global::SharpDX.Vector3;
using Vector3D = global::SharpDX.Vector3;
using DoubleOrSingle = System.Single;

using Prism.Commands;
using System.Windows.Media.Media3D;
using Geometry3D = HelixToolkit.Wpf.SharpDX.Geometry3D;
using Material = HelixToolkit.Wpf.SharpDX.Material;
using PerspectiveCamera = HelixToolkit.Wpf.SharpDX.PerspectiveCamera;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Threading;

namespace CustomViewCubeDemo
{
    public class MainWindowViewModel : DemoCore.BaseViewModel
    {
        //public Geometry3D Geometry { private set; get; }

        private Geometry3D _Geometry;
        public Geometry3D Geometry
        {
            get { return _Geometry; }
            set { SetProperty(ref _Geometry, value); }
        }

        public Geometry3D RectGeometry { private set; get; }
        //public Material Material { private set; get; }

        private Material _Material;
        public Material Material
        {
            get { return _Material; }
            set { SetProperty(ref _Material, value); }
        }

        protected virtual bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(storage, value))
            {
                return false;
            }

            storage = value;
            RaisePropertyChanged(propertyName);
            return true;
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            this.PropertyChanged?.Invoke(this, args);
        }

        protected void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public Geometry3D ViewCubeGeometry1 { private set; get; }
        public Geometry3D ViewCubeGeometry2 { private set; get; }
        public Material ViewCubeMaterial1 { private set; get; }
        public Material ViewCubeMaterial2 { private set; get; }
        public Material ViewCubeMaterial3 { private set; get; }
        public Material ViewCubeMaterial4 { private set; get; }
        public LineGeometry3D Coordinate { private set; get; }
        public BillboardText3D CoordinateText { private set; get; }

        public System.Windows.Media.Media3D.Transform3D ViewCubeTransform3 { private set; get; }

        public MainWindowViewModel()
        {
            
            //InitializeModels();
            //InitializeViewCubes();
            //InitializeCoordinates();
        }

        private void InitializeModels()
        {
            EffectsManager = new DefaultEffectsManager();
            Camera = new PerspectiveCamera()
            {
                Position = new System.Windows.Media.Media3D.Point3D(0, 0, 10),
                LookDirection = new System.Windows.Media.Media3D.Vector3D(0, 0, -10),
                UpDirection = new System.Windows.Media.Media3D.Vector3D(0, 1, 0)
            };

            {
                var builder = new MeshBuilder();
                builder.AddBox(Vector3.Zero, 1, 1, 1);
                //var reader = new ObjReader();
                //var models = reader.Read("bunny.obj");
                //Geometry = models[0].Geometry;
                Material = PhongMaterials.Red;
            }


            {

                var builder = new MeshBuilder();
                IList<Point3D> points = new List<Point3D>
                {
                    new Point3D(0, 0, 0),
                    new Point3D(10, 0, 0),
                    new Point3D(5f, 10, 0)
                }; // Define the vertices of the polygon

                builder.AddPolygon(points);
                Material = PhongMaterials.Red;
                Geometry = builder.ToMesh();

            }



        }

        private void InitializeViewCubes()
        {
            var builder = new MeshBuilder();
            builder.AddPyramid(Vector3.Zero, 10, 10, true);
            ViewCubeGeometry1 = builder.ToMesh();
            ViewCubeMaterial1 = DiffuseMaterials.Orange;

            builder = new MeshBuilder();
            builder.AddDodecahedron(Vector3.Zero, Vector3.UnitX, Vector3.UnitY, 5);
            ViewCubeGeometry2 = builder.ToMesh();
            ViewCubeMaterial2 = DiffuseMaterials.Blue;

            ViewCubeMaterial3 = DiffuseMaterials.Gray;
            ViewCubeMaterial4 = DiffuseMaterials.Pearl;
            //Center the model first and do scaling
            var transform = Matrix.Translation(0, -2, 0) * Matrix.Scaling(3.5f);
            ViewCubeTransform3 = new System.Windows.Media.Media3D.MatrixTransform3D(transform.ToMatrix3D());
        }

        private void InitializeCoordinates()
        {
            var builder = new LineBuilder();
            builder.AddLine(Vector3.Zero, Vector3.UnitX * 5);
            builder.AddLine(Vector3.Zero, Vector3.UnitY * 5);
            builder.AddLine(Vector3.Zero, Vector3.UnitZ * 5);
            Coordinate = builder.ToLineGeometry3D();
            Coordinate.Colors = new Color4Collection(Enumerable.Repeat<Color4>(Color.White, 6));
            Coordinate.Colors[0] = Coordinate.Colors[1] = Color.Red;
            Coordinate.Colors[2] = Coordinate.Colors[3] = Color.Green;
            Coordinate.Colors[4] = Coordinate.Colors[5] = Color.Blue;

            CoordinateText = new BillboardText3D();
            CoordinateText.TextInfo.Add(new TextInfo("X", Vector3.UnitX * 6));
            CoordinateText.TextInfo.Add(new TextInfo("Y", Vector3.UnitY * 6));
            CoordinateText.TextInfo.Add(new TextInfo("Z", Vector3.UnitZ * 6));
        }

        /// <summary>
        /// 线程同步器
        /// </summary>
        public SynchronizationContext context = SynchronizationContext.Current;

        private DelegateCommand _Test;
        public DelegateCommand TestCmd =>
            _Test ?? (_Test = new DelegateCommand(ExecuteTestCmd));

        void ExecuteTestCmd()
        {
            context.Post((o) =>
            {
                InitializeModels();
            }, null);
            
        }
    }
}
