// Puente con la página: window.intrepid lo rellena Assets/WebGLTemplates/IntrepidBall/index.html
mergeInto(LibraryManager.library, {
  IB_Movil: function () { return window.intrepid && window.intrepid.movil ? 1 : 0; },
  IB_Estado: function () { return window.intrepid ? window.intrepid.estado : 2; },
  IB_Girado: function () { return window.intrepid && window.intrepid.girado ? 1 : 0; },
  IB_GravedadX: function () { return window.intrepid ? window.intrepid.x : 0; },
  IB_GravedadY: function () { return window.intrepid ? window.intrepid.y : 0; },
  IB_GravedadZ: function () { return window.intrepid ? window.intrepid.z : -1; },
  IB_Postura: function (eje) { return window.intrepid ? window.intrepid.q[eje] : eje === 3 ? 1 : 0; }
});
