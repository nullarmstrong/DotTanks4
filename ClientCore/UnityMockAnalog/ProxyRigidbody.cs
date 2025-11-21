using System;
using System.Threading;
using System.Runtime.CompilerServices;
using Godot;
using System.Globalization;
using System.Collections.Generic;
using CrossGodot;

namespace UnityMockAnalog.Physics
{
    public partial class ProxyRigidbody : Node3D
    {
        [Export]
        public RigidBody3D targetRigidbbody;
        [Export]
        public bool ForwardMode = true;

        public Quaternion QTGlobalRotation = new Quaternion(0, 0, 0, 1);
        public Quaternion QTLocalRotation = new Quaternion(0, 0, 0, 1);
        public Quaternion QGlobalRotation = new Quaternion(0, 0, 0, 1);
        public Quaternion QLocalRotation = new Quaternion(0, 0, 0, 1);

        [Export]
        public Transform3D GlobalTransformP
        {
            get
            {
                return this.GlobalTransform;
            }
            set
            {

            }
        }

        public float Mass
        {
            get
            {
                return targetRigidbbody.Mass;
            }
            set
            {
                targetRigidbbody.Mass = value;
            }
        }
        [Export]
        public Vector3 LinearVelocity
        {
            get
            {
                return UnTranslateVector(targetRigidbbody.LinearVelocity);
            }
            set
            {
                targetRigidbbody.LinearVelocity = TranslateVector(value);
            }
        }
        [Export]
        public Vector3 AngularVelocity
        {
            get
            {
                return UnTranslateVector(targetRigidbbody.AngularVelocity);
            }
            set
            {
                targetRigidbbody.AngularVelocity = TranslateVector(value);
            }
        }
        [Export]
        public float AngularDamp
        {
            get
            {
                return targetRigidbbody.AngularDamp;
            }
            set
            {
                targetRigidbbody.AngularDamp = value;
            }
        }
        public float LinearDamp
        {
            get
            {
                return targetRigidbbody.LinearDamp;
            }
            set
            {
                targetRigidbbody.LinearDamp = value;
            }
        }
        [Export]
        public Vector3 RotationDegreesP
        {
            get
            {
                return targetRigidbbody.LinearVelocity;
            }
            set
            {
                targetRigidbbody.LinearVelocity = value;
            }
        }
        [Export]
        public Vector3 CenterOfMass
        {
            set
            {
                
            }
            get
            {
                var targetCenter = targetRigidbbody.CenterOfMass;// PhysicsServer.BodyGetDirectState(targetRigidbbody.GetRid()).CenterOfMass;
                return UnTranslateVector(targetCenter);
            }
        }

        public ProxyRigidbody()
        {
            
        }

        public ProxyRigidbody(RigidBody3D rigidbody)
        {
            targetRigidbbody = rigidbody;
        }

        public override void _Ready()
        {
            base._Ready();
            Init();
        }

        private void Init()
        {
            
            this.Scale = new Vector3(-1f, 1f, 1f);
        }

        public override void _PhysicsProcess(double delta)
        {
            base._PhysicsProcess(delta);
            if (targetRigidbbody != null)
            {
                if(ForwardMode)
                {
                    this.GlobalPosition = targetRigidbbody.GlobalPosition;
                    this.GlobalRotation = targetRigidbbody.GlobalRotation;
                    this.Scale = targetRigidbbody.Scale;
                    return;
                }
                //this.Transform = targetRigidbbody.Transform.Scaled(this.Scale);
                var targetGlob = XVector3.GetI(targetRigidbbody.GlobalPosition);
                this.GlobalPosition = new Vector3(targetGlob.x * -1, targetGlob.y, targetGlob.z);
                var rotrender = Quaternion.FromEuler(targetRigidbbody.GlobalRotation);// new Quat(targetRigidbbody.GlobalRotation);
                var newRotRender = new Quaternion()
                {
                    X = rotrender.X * -1f,
                    Y = rotrender.Y,
                    Z = rotrender.Z,
                    W = rotrender.W * -1f
                };
                this.GlobalRotation = newRotRender.GetEuler();

                QTGlobalRotation = Quaternion.FromEuler(targetRigidbbody.GlobalRotation);//new Quat(targetRigidbbody.GlobalRotation);
                QTLocalRotation = Quaternion.FromEuler(targetRigidbbody.Rotation);//new Quat(targetRigidbbody.Rotation);
                QGlobalRotation = newRotRender;
                QLocalRotation = Quaternion.FromEuler(this.Rotation);//new Quat(this.Rotation);
            }
        }


        public void AddForce(Vector3 force, Vector3 position)
        {
            targetRigidbbody.ApplyForce(TranslateVector(force), TranslateVector(position));
        }

        public void AddCentralForce(Vector3 force)
        {
            targetRigidbbody.ApplyCentralForce(TranslateVector(force));
        }

        public void ApplyTorqueImpulse(Vector3 impulse)
        {
            targetRigidbbody.ApplyTorqueImpulse(TranslateVector(impulse));
        }

        public void AddTorque(Vector3 torque)
        {
            targetRigidbbody.ApplyTorque(TranslateVector(torque));
        }

        public Vector3 TranslateVector(Vector3 vector)
        {
            if(ForwardMode)
            {
                return vector;
            }
            var ivec = IVector3.GetI(vector);
            var vectornew = IVector3.GetI(ivec.x * -1, ivec.y, ivec.z);
            vectornew.Real = this.QTGlobalRotation.Multiply((this.QGlobalRotation * -1).Multiply(vectornew.Real));
            return vectornew.Real;
        }

        public Vector3 UnTranslateVector(Vector3 vector)
        {
            if(ForwardMode)
            {
                return vector;
            }
            var ivec = IVector3.GetI(vector);
            var vectornew = IVector3.GetI(ivec.x * -1, ivec.y, ivec.z);
            vectornew.Real = this.QGlobalRotation.Multiply((this.QTGlobalRotation * -1).Multiply(vectornew.Real));
            return vectornew.Real;
        }
    }
}